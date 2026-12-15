namespace indigoERP.Domain.Dtos._Slownik
{
    // Pozycja listy wyboru (symbol i nazwa).
    public class LookupDto
    {
        public int Id { get; set; }
        public string Nazwa { get; set; } = string.Empty;
    }
}