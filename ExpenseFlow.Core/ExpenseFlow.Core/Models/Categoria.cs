using System;
using System.Collections.Generic;
using System.Text;

using System.ComponentModel.DataAnnotations;


namespace ExpenseFlow.Core.Models
{
    public class Categoria
    {
        [Key]
        public int Codigo { get; set; }
        public string Descrip { get; set; } = "";
    }
}
