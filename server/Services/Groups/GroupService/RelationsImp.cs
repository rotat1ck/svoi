using Svoi.API.DTO.Requests.Groups;
using Svoi.API.DTO.Responses.Groups;
using Svoi.API.Enums;
using Svoi.API.Exceptions;
using Svoi.API.Models;

namespace Svoi.API.Services.Groups.GroupService {
    public partial class GroupService : IGroupService {
        public async Task<List<RelationResponse>> GetRelationsAsync(string userId) {
            var relations = await repository.GetRelationsAsync(userId);
            return mapper.Map<List<RelationResponse>>(relations);
        }

        public async Task<RelationResponse> CreateRelationAsync(CreateRelationRequest request, string creatorId) {
            var relations = await repository.GetRelationsAsync(request.user_id);
            Guid invitedUser = Guid.Parse(request.user_id);
            Guid invitedGroup = Guid.Parse(request.group_id);

            // проверка на существование связи
            var existingRelation = relations.FirstOrDefault(r =>
                r.user_id == invitedUser &&
                r.group_id == invitedGroup);

            if (existingRelation != null) {
                if (existingRelation.status == (int)InviteStatusesEnum.Rejected) {
                    // update request
                }
                throw new ObjectExistException("Запрос уже отправлен");
            }

            if (await repository.ValidateUserId(request.user_id.ToString()) == null) {
                throw new NotFoundException("Пользователь не найден");
            }

            // проверка на существование группы из запроса + на владение группой
            var creatorGroups = await repository.GetUserGroupsAsync(creatorId);
            var group = creatorGroups.FirstOrDefault(g => g.id == invitedGroup);

            if (group == null) {
                throw new NotFoundException("Группа не найдена");
            }

            var relation = mapper.Map<Relation>(request);
            relation = await repository.CreateRelationAsync(relation);
            return mapper.Map<RelationResponse>(relation);
        }
    }
}
