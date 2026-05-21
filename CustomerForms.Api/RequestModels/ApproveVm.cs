using System.ComponentModel.DataAnnotations;

namespace CustomerForms.Api.RequestModels
{
    public class ApproveVm
    {
        public long Id { get; set; }
        [Required(ErrorMessage = "Message is required")]
        public string Message { get; set; }
        public bool RejectOrApprove { get; set; }
    }
}
