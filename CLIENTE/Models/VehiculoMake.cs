namespace CLIENTE.Models
{
    public class VehiculoMakeResponse
    {
        public int Count { get; set; }
        public string Message { get; set; }
        public string SearchCriteria { get; set; }
        public List<VehiculoMake> Results { get; set; }
    }

    public class VehiculoMake
    {
        public int Make_ID { get; set; }
        public string Make_Name { get; set; }
    }
}
