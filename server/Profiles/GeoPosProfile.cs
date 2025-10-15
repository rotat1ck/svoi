using AutoMapper;
using Svoi.API.DTO.Requests.Friends;
using Svoi.API.DTO.Responses.Friends;
using Svoi.API.Models;

namespace Svoi.API.Profiles {
    public class GeoPosProfile : Profile {
        public GeoPosProfile() {
            CreateMap<GeoPosRequest, GeoPos>();
            CreateMap<GeoPos, GeoPosResponse>();
        }
    }
}
