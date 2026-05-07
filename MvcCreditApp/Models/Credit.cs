using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace MvcCreditApp.Models
{
    public class Credit
    {
        public virtual int CreditId { get; set; }

        [DisplayName("Название продукта")]
        public virtual string Head { get; set; }

        [DisplayName("Максимальны срок")]
        [Required]
        public virtual int Period { get; set; }

        [DisplayName("Максимальная сумма")]
        [Required]
        public virtual int Sum { get; set; }

        [DisplayName("Процентная ставка, %")]
        [Required]
        public virtual int Procent { get; set; }
    }
}
