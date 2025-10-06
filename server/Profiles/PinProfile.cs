using AutoMapper;
using Svoi.API.DTO.Requests.Pins;
using Svoi.API.DTO.Responses.Pins;
using Svoi.API.Models;

namespace Svoi.API.Profiles {
    public class PinProfile : Profile{
        public PinProfile() {
            CreateMap<CreatePinRequest, Pin>();
            CreateMap<UpdatePinRequest, Pin>();
            CreateMap<Pin, PinResponse>();
        }
    }
}
