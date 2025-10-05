using AutoMapper;
using Svoi.API.DTO.Requests.Groups;
using Svoi.API.DTO.Responses.Groups;
using Svoi.API.Models;

namespace Svoi.API.Profiles {
    public class RelationsProfile : Profile {
        public RelationsProfile() {
            CreateMap<CreateRelationRequest, Relation>();
            CreateMap<UpdateRelationRequest, Relation>();
            CreateMap<CreateRelationRequest, UpdateRelationRequest>();
            CreateMap<Relation, RelationResponse>();
        }
    }
}
