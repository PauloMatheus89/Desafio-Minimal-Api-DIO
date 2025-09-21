using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MinimalAPI.Domain.DTOs;
using MinimalAPI.Domain.Entities;
using MinimalAPI.Domain.ModelViews;

namespace MinimalAPI.Domain.Interfaces
{
    //? Significa que podemos retornar um resultado nulo
    public interface IAdmnistratorServices
    {
        Administrator? Login(LoginDTO loginDTO);

        void Create(Administrator administrator);

        void UpdateAdmnistrator(int id, Administrator administrator);

        void Delete(Administrator administrator);

        AdmnistratorModelView GetById(int id);

        Administrator GetByIdForDelete(int id);

        List<AdmnistratorModelView> GetAllAdmnistrators(int pagina = 1);
    }
}