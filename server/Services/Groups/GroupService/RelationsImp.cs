using Azure.Core;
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

        public async Task<RelationResponse> CreateRelationAsync(CreateRelationRequest request, string requesterId) {
            var relations = await repository.GetRelationsAsync(request.user_id);
            Guid invitedUser = Guid.Parse(request.user_id);
            Guid invitedGroup = Guid.Parse(request.group_id);

            if (await repository.ValidateUserIdAsync(request.user_id.ToString()) == null) {
                throw new NotFoundException("Пользователь не найден");
            }

            if (request.user_id == requesterId) {
                throw new InvalidActionException("Невозможно пригласить самого себя");
            }

            // проверка на существование группы из запроса + на владение группой
            var creatorGroups = await repository.GetUserGroupsAsync(requesterId);
            var group = creatorGroups.FirstOrDefault(g => g.id == invitedGroup);

            if (group == null) {
                throw new NotFoundException("Группа не найдена");
            }

            // проверка на существование связи
            var existingRelation = relations.FirstOrDefault(r =>
                r.user_id == invitedUser &&
                r.group_id == invitedGroup);

            if (existingRelation != null) {
                // если запрос был ранее отвергнут, производим обновление
                if (existingRelation.status == (int)InviteStatusesEnum.Rejected) {
                    // конвертируем запрос на создание в запрос на обновление
                    UpdateRelationRequest updateRequest = mapper.Map<UpdateRelationRequest>(request);
                    updateRequest.id = existingRelation.id.ToString();
                    updateRequest.status = (int)InviteStatusesEnum.Send;
                    var updatedResponse = await UpdateRelationAsync(updateRequest, requesterId);
                    return updatedResponse;
                } else {
                    throw new ObjectExistException("Запрос уже отправлен");
                }
            }

            var relation = mapper.Map<Relation>(request);
            relation = await repository.CreateRelationAsync(relation);
            return mapper.Map<RelationResponse>(relation);
        }

        public async Task<RelationResponse> UpdateRelationAsync(UpdateRelationRequest request, string requesterId) {
            var relation = await repository.GetRelationByIdAsync(request.id);
            if (relation == null) {
                throw new NotFoundException("Запрос не найден");
            }

            // логически невозможный сценарий, хз зачем я его сделал
            var relationGroup = await repository.GetGroupByIdAsync(relation.group_id.ToString());
            if (relationGroup == null) {
                throw new NotFoundException("Группа не найдена");
            }

            // проверка статуса на существование
            if (!Enum.IsDefined(typeof(InviteStatusesEnum), request.status)) {
                throw new NotFoundException("Статус не определен");
            }

            // если запрос делает получатель
            if (requesterId == relation.user_id.ToString()) {
                // проверка на лимит групп
                var userGroups = await repository.GetGroupsAsync(requesterId);
                if (userGroups.Count >= 3) {
                    throw new LimitExceededException("Достигнут лимит групп");
                }
            // если запрос делает отправитель
            } else if (requesterId == relationGroup.owner_user_id.ToString()) {
                // подтвердить запрос может только получатель
                // проверка только на 1, потому как отправитель может установить "Rejected" т.е. отменить запрос
                if (request.status == 1) {
                    throw new AccessDeniedException("Отправитель не может подтвердить запрос");
                }
            // 403 всем остальным
            } else {
                throw new AccessDeniedException("");
            }

            mapper.Map(request, relation);
            relation = await repository.UpdateRelationAsync(relation);
            return mapper.Map<RelationResponse>(relation);
        }

        public async Task RemoveRelationAsync(RemoveRelationRequest request, string requesterId) {
            var relation = await repository.GetRelationByIdAsync(request.id);
            if (relation == null) {
                throw new NotFoundException("Запрос не найден");
            }

            var relationGroup = await repository.GetGroupByIdAsync(relation.group_id.ToString());

            // только создатель и получатель могут удалить запрос
            if (requesterId != relation.user_id.ToString() && requesterId != relationGroup!.owner_user_id.ToString()) {
                throw new AccessDeniedException("");
            }

            await repository.RemoveRelationAsync(relation);
        }
    }
}
