using AVLacasa.Domain.Entities;
using AVLacasa.Persistence.Repositories;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace AVLacasa.Application.Models
{
    public class ContactDetailModel
    {
    }

    public class ContactDetail_Search : BaseSearchEntity
    {
        public long RefId { get; set; }

        [DefaultValue("Customer")]
        public string? RefType { get; set; }
    }

    public class ContactDetail_Request : BaseEntity
    {
        public int? RefId { get; set; }

        [DefaultValue("Customer")]
        public string? RefType { get; set; }
        public string? ContactPerson { get; set; }
        public string? MobileNumber { get; set; }
        public string? EmailId { get; set; }

        [DefaultValue(false)]
        public bool? IsContactPan { get; set; }
        public string? PanNumber { get; set; }

        [JsonIgnore]
        public string? PanCardImageFileName { get; set; }
        public string? PanCardOriginalFileName { get; set; }
        public string? PanCardImage_Base64 { get; set; }

        [DefaultValue(false)]
        public bool? IsContactAadhar { get; set; }
        public string? AadharNumber { get; set; }

        [JsonIgnore]
        public string? AadharCardImageFileName { get; set; }
        public string? AadharCardOriginalFileName { get; set; }
        public string? AadharCardImage_Base64 { get; set; }
        
        public bool? IsDefault { get; set; }
        public bool? IsActive { get; set; }
    }

    public class ContactDetail_Response : BaseResponseEntity
    {
        public int? RefId { get; set; }
        public string? RefType { get; set; }
        public string? ContactPerson { get; set; }
        public string? MobileNumber { get; set; }
        public string? EmailId { get; set; }
        public bool? IsContactPan { get; set; }
        public string? PanNumber { get; set; }
        public string? PanCardImageFileName { get; set; }
        public string? PanCardOriginalFileName { get; set; }
        public string? PanCardImageURL { get; set; }
        public bool? IsContactAadhar { get; set; }
        public string? AadharNumber { get; set; }
        public string? AadharCardImageFileName { get; set; }
        public string? AadharCardOriginalFileName { get; set; }
        public string? AadharCardImageURL { get; set; }

        public bool? IsDefault { get; set; }
        public bool? IsActive { get; set; }
    }
}
