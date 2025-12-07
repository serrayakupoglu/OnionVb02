using AutoMapper;
using OnionVb02.Application.DTOInterfaces;
using OnionVb02.Application.ManagerInterfaces;
using OnionVb02.Contract.RepositoryInterfaces;
using OnionVb02.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Markup;
using static OnionVb02.InnerInfrastructure.Delegates.ErrorHandlerDelegate;

namespace OnionVb02.InnerInfrastructure.ManagerConcretes
{
    public abstract class BaseManager<T, U> : IManager<T, U> where T : class, IDto where U : class, IEntity
    {
        private readonly IRepository<U> _repository;
        protected readonly IMapper _mapper;
        protected readonly ErrorHandler _errorHandler;

        public BaseManager(IRepository<U> repository, IMapper mapper,ErrorHandler errorHandler)
        {
            _repository = repository;
            _mapper = mapper;
            _errorHandler = errorHandler;
        }
        protected async Task<T> ExecuteAsync<T>(Func<Task<T>> func, string context)
        {
            try
            {
                return await func();
            }
            catch (Exception ex)
            {
                _errorHandler?.Invoke(ex, context);
                throw;
            }
        }

        protected async Task ExecuteAsync(Func<Task> func, string context)
        {
            try
            {
                await func();
            }
            catch (Exception ex)
            {
                _errorHandler?.Invoke(ex, context);
                throw;
            }
        }
               public async Task CreateAsync(T entity)
        {
            await ExecuteAsync(async () =>
            {
                U domainEntity = _mapper.Map<U>(entity);
                domainEntity.CreatedDate = DateTime.Now;
                domainEntity.Status = Domain.Enums.DataStatus.Inserted;

                await _repository.CreateAsync(domainEntity);

            }, "CreateAsync");
        }

        public async Task UpdateAsync(T entity)
        {
            await ExecuteAsync(async () =>
            {
                U originalValue = await _repository.GetByIdAsync(entity.Id);

                U newValue = _mapper.Map<U>(entity);
                newValue.UpdatedDate = DateTime.Now;
                newValue.Status = Domain.Enums.DataStatus.Updated;

                await _repository.UpdateAsync(originalValue, newValue);

            }, "UpdateAsync");
        }

        public async Task<string> SoftDeleteAsync(int id)
        {
            return await ExecuteAsync(async () =>
            {
                U originalValue = await _repository.GetByIdAsync(id);

                if (originalValue == null || originalValue.Status == Domain.Enums.DataStatus.Deleted)
                    return "Veri ya zaten pasif ya da bulunamadı";

                originalValue.Status = Domain.Enums.DataStatus.Deleted;
                originalValue.DeletedDate = DateTime.Now;

                await _repository.SaveChangesAsync();

                return $"{id} id'li veri pasife çekilmiştir";

            }, "SoftDeleteAsync");
        }

        public async Task<string> HardDeleteAsync(int id)
        {
            return await ExecuteAsync(async () =>
            {
                U originalValue = await _repository.GetByIdAsync(id);

                if (originalValue == null || originalValue.Status != Domain.Enums.DataStatus.Deleted)
                    return "Sadece bulunabilen ve pasif veriler silinebilir";

                await _repository.DeleteAsync(originalValue);

                return $"{id} id'li veri silinmiştir";

            }, "HardDeleteAsync");
        }

        public async Task<List<T>> GetAllAsync()
        {
            return await ExecuteAsync(async () =>
            {
                List<U> values = await _repository.GetAllAsync();
                return _mapper.Map<List<T>>(values);

            }, "GetAllAsync");
        }

        public async Task<T> GetByIdAsync(int id)
        {
            return await ExecuteAsync(async () =>
            {
                U value = await _repository.GetByIdAsync(id);
                return _mapper.Map<T>(value);

            }, "GetByIdAsync");
        }

        public List<T> GetActives()
        {
            return ExecuteAsync(() =>
            {
                List<U> values = _repository.Where(x => x.Status != Domain.Enums.DataStatus.Deleted).ToList();
                return Task.FromResult(_mapper.Map<List<T>>(values));

            }, "GetActives").Result;
        }

        public List<T> GetPassives()
        {
            return ExecuteAsync(() =>
            {
                List<U> values = _repository.Where(x => x.Status == Domain.Enums.DataStatus.Deleted).ToList();
                return Task.FromResult(_mapper.Map<List<T>>(values));

            }, "GetPassives").Result;
        }

        public List<T> GetUpdateds()
        {
            return ExecuteAsync(() =>
            {
                List<U> values = _repository.Where(x => x.Status == Domain.Enums.DataStatus.Updated).ToList();
                return Task.FromResult(_mapper.Map<List<T>>(values));

            }, "GetUpdateds").Result;
        }
    }
}
