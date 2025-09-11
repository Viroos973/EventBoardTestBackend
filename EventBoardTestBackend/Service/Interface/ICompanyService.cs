using EventBoardTestBackend.DTO;

namespace EventBoardTestBackend.Service.Interface
{
    public interface ICompanyService
    {
        Task<List<CompanyDTO>> GetAllCompanies();
        Task<CompanyDTO> CreateCompany(CreateCompanyDTO companyDto);
        Task<CompanyDTO> UpdateCompany(Guid id, CreateCompanyDTO companyDto);
        Task<bool> DeleteCompany(Guid id);
        Task<bool> AssignManagerToCompany(Guid userId, Guid companyId);
        Task<bool> ApproveManager(Guid userId, Guid myId);
        Task<bool> RejectManager(Guid userId, Guid myId);
        Task<List<CompanyManagerDTO>> GetPendingManagers(Guid myId);
    }
}
