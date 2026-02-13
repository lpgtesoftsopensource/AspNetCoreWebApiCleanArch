using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using CleanArchApi.Application.Interfaces;
using CleanArchApi.Application.ViewModels.User;

namespace CleanArchApi.WebApi.Controllers
{
    [ApiController]
    [Route("api/users")]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;
        private IMemoryCache _memoryCache;
        private string _allUsersKey="All_User_Cache";

        public UsersController(IUserService userService,IMemoryCache memoryCache)
        {
            _userService=userService;
            _memoryCache=memoryCache;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            UserListViewModel userListViewModel;
            userListViewModel=(UserListViewModel)_memoryCache.Get(_allUsersKey);
            if (userListViewModel==null)
            {
                userListViewModel=_userService.GetUsers();
                _memoryCache.Set(_allUsersKey,userListViewModel,new MemoryCacheEntryOptions().
                SetSlidingExpiration(TimeSpan.FromMinutes(15)).
                SetAbsoluteExpiration(TimeSpan.FromMinutes(1)));                
            }

            if (userListViewModel!=null)
            {
                return Ok(userListViewModel);
            }
            else
            {
                return NotFound();
            }
        }
        [HttpGet("{id}")]
        [ResponseCache(Duration =300)]
        public IActionResult GetById(int id)
        {
            var user=_userService.GetUserByID(id);
            if (user!=null)
            {
                return Ok(user);
            }else
            {
                return NotFound();
            }

        }

        [HttpPost]
        public IActionResult AddOrEdit(UserViewModel model)
        {            
            if (model.Id==0)
            {
                model=_userService.AddUser(model);
            }else
            {
                _userService.EditUser(model);
            }

            _memoryCache.Remove(_allUsersKey);
            return Ok(model);
        }

        [HttpDelete]
        public IActionResult Delete(int id)
        {            
            var user=_userService.GetUserByID(id);
            var status=false;
            if (user!=null)
            {
                status=_userService.DeleteUser(id);
                _memoryCache.Remove(_allUsersKey);
                return Ok(user);
            }else
            {
                return NotFound(status);
            }
        }

    }
}