using AutoMapper;
using Svoi.API.DTO.Requests.Pins;
using Svoi.API.DTO.Responses.Pins;
using Svoi.API.Models;

namespace Svoi.API.Profiles {
    public class SharedPinProfile : Profile {
        public SharedPinProfile() {
            CreateMap<CreateSharedPinRequest, SharedPin>();
            CreateMap<SharedPin, SharedPinResponse>();
        }
    }
}
