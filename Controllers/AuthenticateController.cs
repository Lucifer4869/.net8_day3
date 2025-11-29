using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using StoreAPI.Models;

namespace StoreAPI.Controller;


[ApiController]
[Route("api/[controller]")]
public class AuthenticateController : ControllerBase
{
    //สร้าง constructor
    private readonly UserManager<IdentityUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly IConfiguration _configuration;

    public AuthenticateController(
        UserManager<IdentityUser> userManager,
        RoleManager<IdentityRole> roleManager,
        IConfiguration configuration)
    {
        _userManager = userManager;
        _roleManager = roleManager;
        _configuration = configuration;
    }

    //register for nomal user
    [HttpPost]
    [Route("register")]
    public async Task<IActionResult> Register([FromBody] Models.RegisterModel model)

    {
        var userExists = await _userManager.FindByNameAsync(model.Username);
        if (userExists != null)
            return StatusCode(StatusCodes.Status500InternalServerError, new Models.Response 
            { Status = "Error", 
            Message = "User already exists!" });

        IdentityUser user = new()
        {
            Email = model.Email,
            SecurityStamp = Guid.NewGuid().ToString(),
            UserName = model.Username
        };
        var result = await _userManager.CreateAsync(user, model.Password);
        if (!result.Succeeded)
            return StatusCode(StatusCodes.Status500InternalServerError, new Models.Response 
            { Status = "Error", 
            Message = "User creation failed! Please check user details and try again." 
            }
        );

       

    return Ok(new Models.Response 
    { Status = "Success",
     Message = "User created successfully!" });
    }

    //register for admin user
    [HttpPost]
    [Route("register-admin")]

    public async Task<IActionResult> RegisterAdmin([FromBody] Models.RegisterModel model)
    {
        var userExists = await _userManager.FindByNameAsync(model.Username);
        if (userExists != null)
            return StatusCode(StatusCodes.Status500InternalServerError, new Models.Response
            { Status = "Error",
              Message = "User already exists!" });

        IdentityUser user = new()
        {
            Email = model.Email,
            SecurityStamp = Guid.NewGuid().ToString(),
            UserName = model.Username
        };
        var result = await _userManager.CreateAsync(user, model.Password);
        if (!result.Succeeded)
            return StatusCode(StatusCodes.Status500InternalServerError, new Models.Response
            { Status = "Error",
              Message = "User creation failed! Please check user details and try again."
            }
        );

        //check role
        if (!await _roleManager.RoleExistsAsync(UserRoles.Admin))
            await _roleManager.CreateAsync(new IdentityRole(UserRoles.Admin));
        if (!await _roleManager.RoleExistsAsync(UserRoles.Manager))
            await _roleManager.CreateAsync(new IdentityRole(UserRoles.Manager));
        if (!await _roleManager.RoleExistsAsync(UserRoles.User))
            await _roleManager.CreateAsync(new IdentityRole(UserRoles.User));

    
        return Ok(new Models.Response
        { Status = "Success",
          Message = "User created successfully!"
        });
    }
    
    //login 
    [HttpPost]
    [Route("login")]
    public async Task<IActionResult> Login([FromBody] LoginModel model)
    {
       var user = await _userManager.FindByNameAsync(model.Username);
       if (user != null && await _userManager.CheckPasswordAsync(user, model.Password!))
       {
          var userRoles = await _userManager.GetRolesAsync(user);

          var authClaims = new List<Claim>
          {
              new Claim(ClaimTypes.Name, user.UserName!),
              new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
          };

          foreach (var userRole in userRoles)
          {
              authClaims.Add(new Claim(ClaimTypes.Role, userRole));
          }

          var token = GetToken(authClaims);

          return Ok(new
          {
              token = new JwtSecurityTokenHandler().WriteToken(token),
              expiration = token.ValidTo
          });
       }
         return Unauthorized();
    }

    //method for generate JWT Token
    private JwtSecurityToken GetToken(List<Claim> authClaims)
    {
       var authSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["JWT:Secret"]!));
        var token = new JwtSecurityToken(
         issuer: _configuration["JWT:ValidIssuer"],
         audience: _configuration["JWT:ValidAudience"],
         expires: DateTime.Now.AddDays(1),
         claims: authClaims,
         signingCredentials: new SigningCredentials(authSigningKey, SecurityAlgorithms.HmacSha256)
     );
        return token;
    }

}