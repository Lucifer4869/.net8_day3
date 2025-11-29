using System;
using System.Collections.Generic;
using System.Text.Json.Serialization; // <--- 1. เพิ่มบรรทัดนี้

namespace StoreAPI.Models;

public partial class product
{
    internal string image_path;

    public int product_id { get; set; }

    public int? category_id { get; set; }

    public string? product_name { get; set; }

    public decimal? unit_price { get; set; }

    public string? product_picture { get; set; }

    public int? unit_in_stock { get; set; }

    public DateTime? created_date { get; set; }

    public DateTime? modified_date { get; set; }

    // 2. ใส่ [JsonIgnore] ตรงนี้ เพื่อบอกว่าไม่ต้องแปลง property นี้เป็น JSON
    // (เป็นการตัดวงจรลูป Product -> Category -> Product)
    [JsonIgnore] 
    public virtual category? category { get; set; }
}