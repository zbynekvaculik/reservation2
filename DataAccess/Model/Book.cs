using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;
using DataAccess.Interface;

namespace DataAccess.Model
{
    public class Book : IEntity
    {
        public virtual int Id { get; set; }

        [Required(ErrorMessage="Nazev knihy je vyzadovan")]
        public virtual string Name { get; set; }

        [Required(ErrorMessage = "Autor knihy je vyzadovan")]
        public virtual string Author { get; set; }

        [Range(1950, 2100, ErrorMessage="Rok vydani vyzadovan v rozsahu 1950 - 2100")]
        [Required(ErrorMessage = "Rok vydani je vyzadovan")]
        public virtual int PublishedYear { get; set; }

        [AllowHtml]
        public virtual string Description { get; set; }

        public virtual string ImageName { get; set; }

        public virtual BookCategory Category { get; set; }

        public virtual int UserId { get; set; }

        public virtual int RequestApproved { get; set; }

        public virtual DateTime TimeRequest { get; set; }

        public virtual DateTime TimeApproval { get; set; }
    }
}
