using System;

namespace SINVOICE.Models
{
    public class B1Session
    {
        public string B1SESSION { get; set; }
        public string ROUTEID { get; set; }
        public DateTime? B1ValidTo { get; set; }
        public string ErrMsg { get; set; }

        /// <summary>
        /// Check session timeout
        /// </summary>
        /// <returns></returns>
        public bool IsExpired()
        {
            bool expired = true;
            if (this.B1ValidTo.HasValue && this.B1ValidTo.Value > DateTime.Now && !string.IsNullOrEmpty(B1SESSION))
                expired = false;
            return expired;
        }

    }
}