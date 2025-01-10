namespace TEO.EFModels
{
    public class TEOUserVisibilityException
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string UserAccount { get; set; }

        [Required]
        public string SiteCode { get; set; }
              
    }
}



