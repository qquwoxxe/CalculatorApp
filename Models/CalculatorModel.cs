using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace CalculatorApp.Models
{
    public class CalculatorModel
    {
        [Required(ErrorMessage = "Поле 'Первое число' обязательно для заполнения")]
        [Range(0, 65535, ErrorMessage = "Значение должно быть от 0 до 65535")]
        public ushort Operand1 { get; set; }
        [Required(ErrorMessage = "Поле 'Второе число' обязательно для заполнения")]
        public double Operand2 { get; set; }

        public string Operation { get; set; }

        public double Result { get; set; }
    }
}