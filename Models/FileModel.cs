using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace CompanyProject.Models
{
    public class FileModel
    {
        public int Id { get; set; }
        public string FileName { get; set; }
        public int CompanyId { get; set; }
    }
}