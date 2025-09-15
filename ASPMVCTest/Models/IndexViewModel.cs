using System.ComponentModel.DataAnnotations;

namespace ASPMVCTest.Models
{
    public enum Operation { ADD, SUB, MUL, DIV }
    public class IndexViewModel
    {
        [Display(Name = "LHS")]
        public double Lhs { get; set; }
        [Display(Name = "RHS")]
        public double Rhs { get; set; }
        [Display(Name = "Operation")]
        public Operation Op { get; set; }
        [Display(Name = "Result")]
        public double Result { get; set; }
    }
}
