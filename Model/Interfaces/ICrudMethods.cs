namespace manufacture_practice.Model.Interfaces
{
    public interface ICrudMethods<TRequest, TResponse>
    {
        Task<List<TResponse>> GetAllAsync();
        Task<TResponse> GetByIdAsync(int id);
        Task<TResponse> CreateAsync(TRequest request);
        Task<bool> UpdateAsync(int id, TRequest request);
        Task<bool> Delete(int id);
    }
}