namespace Models
{
    public class Product
    {
        public int id { get; set; }
        public string name { get; set; }
        public string description { get; set; }
        public string sku { get; set; }
        public string barcode { get; set; }
        public string category { get; set; }
        public string brand { get; set; }
        public string supplier { get; set; }
        public string cost_price { get; set; }
        public string selling_price { get; set; }
        public string discount { get; set; }
        public int quantity { get; set; }
        public int min_stock { get; set; }
        public string weight { get; set; }
        public string dimensions { get; set; }
        public string color { get; set; }
        public string size { get; set; }
        public string image_url { get; set; }
        public int is_active { get; set; }
        public string created_at { get; set; }
        public string updated_at { get; set; }
    }
}