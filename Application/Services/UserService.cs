using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CleanArchApi.Application.Interfaces;
using CleanArchApi.Application.ViewModels.User;
using CleanArchApi.Domain.Interfaces;
using CleanArchApi.Domain.Models;
using AutoMapper;

namespace CleanArchApi.Application.Services
{
    public class UserService: IUserService
    {
        
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;

        public UserService (IUserRepository userRepository,IMapper mapper)
        {
            _mapper=mapper;
            _userRepository=userRepository;
        }
       public UserViewModel AddUser(UserViewModel userRequest)
        {
            var user =_mapper.Map<User>(userRequest);
            var addUser=_userRepository.Add(user);
            _userRepository.SaveChanges();
            return _mapper.Map<UserViewModel>(addUser);
        }
        public void EditUser (UserViewModel userRequest)
        {
            var user=_mapper.Map<User>(userRequest);
            _userRepository.Update(user);
            _userRepository.SaveChanges();
        }

        public bool DeleteUser(int id)
        {
            var user = _userRepository.GetById(id);
            if(user!=null)
            {
                _userRepository.Delete(user);
                _userRepository.SaveChanges();
                return true;
            }
            else{
                return false;
            }
        } 

       public UserListViewModel GetUsers()
        {
            var users=_userRepository.GetAll();
            var userListViewModel=_mapper.Map<IEnumerable<UserViewModel>>(users);
            return new UserListViewModel()
            {
                users=userListViewModel
            };
        }
        public UserViewModel GetUserByID(int id)
        {
            User user=_userRepository.GetById(id);
            return _mapper.Map<UserViewModel>(user);
        }

 



    }
}