using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Domain.Entites
{
    public class RequestHistory {

        public int Id { get; set; }
        public string requestName { get; set; }
        public DateTime dateofstarts { get; set; }
        public DateTime dateofEnd { get; set; }

        public int RequestId { get; set; }
        [ForeignKey("RequestId")]
        public Request Request { get; set; }

        public Guid UserId { get; set; }
        [ForeignKey("UserId")]
        public User User { get; set; }


    }
}
