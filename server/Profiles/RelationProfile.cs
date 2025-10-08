using AutoMapper;
using Svoi.API.DTO.Requests.Groups;
using Svoi.API.DTO.Responses.Groups;
using Svoi.API.Models;

namespace Svoi.API.Profiles {
    public class RelationProfile : Profile {
        public RelationProfile() {
            CreateMap<CreateRelationRequest, Relation>();
            CreateMap<UpdateRelationRequest, Relation>();
            CreateMap<CreateRelationRequest, UpdateRelationRequest>();
            CreateMap<Relation, RelationResponse>();
        }
    }
}
