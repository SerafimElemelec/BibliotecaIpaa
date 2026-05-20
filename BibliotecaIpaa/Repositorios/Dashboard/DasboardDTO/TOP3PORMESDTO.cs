namespace BibliotecaIpaa.Repositorios.Dashboard.DasboardDTO
{
    public class TOP3PORMESDTO
    {
        public int Id { get; set; }
        public string Titulo { get; set; }
        public string AnoMes { get; set; }
        public int TotalEmprestimos { get; set; }
        public int RankMes { get; set; }
    }
}
