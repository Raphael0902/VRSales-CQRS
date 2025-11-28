
using System.Collections.Generic;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using StorIA.Core.Application.DTOs;
using StorIA.Core.Application.DTOs.ReadModels;

namespace StorIA.Api.NativeAOT
{
    [JsonSerializable(typeof(object))]
    [JsonSerializable(typeof(Dictionary<string, string>))]
    [JsonSerializable(typeof(List<string>))]

    // --- DTOs from src/Application/DTOs ---
    [JsonSerializable(typeof(AccountDto))]
    [JsonSerializable(typeof(AssignPermissionsToRoleRequestDto))]
    [JsonSerializable(typeof(AuthResultDto))]
    [JsonSerializable(typeof(ChangePasswordRequestDto))]
    [JsonSerializable(typeof(ConnectorDto))]
    [JsonSerializable(typeof(CreateFieldDefinitionRequestDto))]
    [JsonSerializable(typeof(CreateItemRequestDto))]
    [JsonSerializable(typeof(CreateRoleRequestDto))]
    [JsonSerializable(typeof(CustomerDto))]
    [JsonSerializable(typeof(DashboardMetricsDto))]
    [JsonSerializable(typeof(DashboardStatsDto))]
    [JsonSerializable(typeof(FieldDefinitionDto))]
    [JsonSerializable(typeof(GeneralLedgerEntryDto))]
    [JsonSerializable(typeof(InvoiceDto))]
    [JsonSerializable(typeof(ItemDto))]
    [JsonSerializable(typeof(JitProvisioningInfo))]
    [JsonSerializable(typeof(LoginRequestDto))]
    [JsonSerializable(typeof(MovementDto))]
    [JsonSerializable(typeof(PermissionDto))]
    [JsonSerializable(typeof(QueryParameters))]
    [JsonSerializable(typeof(QuoteDto))]
    [JsonSerializable(typeof(RefreshTokenRequestDto))]
    [JsonSerializable(typeof(RegisterMovementRequestDto))]
    [JsonSerializable(typeof(RegisterUserRequestDto))]
    [JsonSerializable(typeof(RoleDto))]
    [JsonSerializable(typeof(SalesAnalyticsDto))]
    [JsonSerializable(typeof(SalesOrderDto))]
    [JsonSerializable(typeof(UpdateItemRequestDto))]
    [JsonSerializable(typeof(UpdateProfileRequestDto))]
    [JsonSerializable(typeof(UpdateUserRequestDto))]
    [JsonSerializable(typeof(UserDto))]

    // --- DTOs from src/Application/DTOs/SchemaDtos.cs ---
    [JsonSerializable(typeof(CreateFieldRequestDto))]
    [JsonSerializable(typeof(UpdateFieldRequestDto))]
    [JsonSerializable(typeof(EntitySchemaDto))]

    // --- DTOs from src/Application/DTOs/WorkflowDtos.cs ---
    [JsonSerializable(typeof(CreateWorkflowRequestDto))]
    [JsonSerializable(typeof(UpdateWorkflowRequestDto))]
    [JsonSerializable(typeof(WorkflowDto))]

    // --- Common PagedResult Instantiations ---
    [JsonSerializable(typeof(PagedResult<ItemDto>))]
    [JsonSerializable(typeof(PagedResult<UserDto>))]
    [JsonSerializable(typeof(PagedResult<RoleDto>))]
    [JsonSerializable(typeof(PagedResult<CustomerDto>))]

    public partial class JsonContext : JsonSerializerContext
    {
    }
}
