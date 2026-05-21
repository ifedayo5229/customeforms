using System.ComponentModel.DataAnnotations;

namespace CustomerForms.API.RequestModels
{
    public class ApproveConfirmationVm:Model
    {
        public long Id { get; set; }
        [Required(ErrorMessage = "Comment is required")]
        public string Comment { get; set; }
    }
}
