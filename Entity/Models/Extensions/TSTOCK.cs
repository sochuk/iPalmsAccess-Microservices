using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace iPalmsAccess.Entity.Models
{
    public partial class TSTOCK
    {
        [NotMapped()]
        public decimal NET0 => IN0 - OUT0;
        [NotMapped()]
        public decimal NET1 => IN1 - OUT1;
        [NotMapped()] 
        public decimal NET2 => IN2 - OUT2;
        [NotMapped()] 
        public decimal NET3 => IN3 - OUT3;
        [NotMapped()] 
        public decimal NET4 => IN4 - OUT4;
        [NotMapped()] 
        public decimal NET5 => IN5 - OUT5;
        [NotMapped()] 
        public decimal NET6 => IN6 - OUT6;
        [NotMapped()] 
        public decimal NET7 => IN7 - OUT7;
        [NotMapped()] 
        public decimal NET8 => IN8 - OUT8;
        [NotMapped()] 
        public decimal NET9 => IN9 - OUT9;
        [NotMapped()] 
        public decimal NET10 => IN10 - OUT10;
        [NotMapped()] 
        public decimal NET11 => IN11 - OUT11;
        [NotMapped()] 
        public decimal NET12 => IN12 - OUT12;


        [NotMapped()] 
        public decimal NETAMOUNT1 => AMOUNTIN1 - AMOUNTOUT1;
        [NotMapped()] 
        public decimal NETAMOUNT2 => AMOUNTIN2 - AMOUNTOUT2;
        [NotMapped()] 
        public decimal NETAMOUNT3 => AMOUNTIN3 - AMOUNTOUT3;
        [NotMapped()] 
        public decimal NETAMOUNT4 => AMOUNTIN4 - AMOUNTOUT4;
        [NotMapped()] 
        public decimal NETAMOUNT5 => AMOUNTIN5 - AMOUNTOUT5;
        [NotMapped()] 
        public decimal NETAMOUNT6 => AMOUNTIN6 - AMOUNTOUT6;
        [NotMapped()] 
        public decimal NETAMOUNT7 => AMOUNTIN7 - AMOUNTOUT7;
        [NotMapped()] 
        public decimal NETAMOUNT8 => AMOUNTIN8 - AMOUNTOUT8;
        [NotMapped()] 
        public decimal NETAMOUNT9 => AMOUNTIN9 - AMOUNTOUT9;
        [NotMapped()] 
        public decimal NETAMOUNT10 => AMOUNTIN10 - AMOUNTOUT10;
        [NotMapped()] 
        public decimal NETAMOUNT11 => AMOUNTIN11 - AMOUNTOUT11;
        [NotMapped()] 
        public decimal NETAMOUNT12 => AMOUNTIN12 - AMOUNTOUT12;

    }
}
