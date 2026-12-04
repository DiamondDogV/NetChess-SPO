using Chess.Dal.Interfaces;
using Chess.Dal.Repositories;
using Chess.Domain.Entities;
using Chess.Domain.Responces;
using Chess.Service.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using static Chess.Domain.Enums.Enums;

namespace Chess.Service.Implementations
{
    public class UserService : IUserService
    {
        IUserRepository rep;
        public UserService(IUserRepository rep) { this.rep = rep; }

        public ClaimsIdentity Authentication(User user)
        {
            var claims = new List<Claim>
    {
        new Claim(ClaimsIdentity.DefaultNameClaimType, user.Email),
        new Claim(ClaimTypes.NameIdentifier, user.Id.ToString())
    };
            return new ClaimsIdentity(claims, "ApplicationCookie", ClaimsIdentity.DefaultNameClaimType, ClaimsIdentity.DefaultRoleClaimType);
        }

        public async Task<IBaseResponce<bool>> CreateAsync(User entity)
        {
            try
            {
                if (entity != null)
                {
                    User user = await rep.GetByEmail(entity.Email);
                    if (user == null)
                    {
                        bool res = await rep.Create(entity);
                        if (res)
                        {
                            return new BaseResponce<bool>()
                            {
                                Data = res,
                                Code = Domain.Enums.Enums.ResponceCodes.Ok,
                            };
                        }
                        else
                        {
                            return new BaseResponce<bool>()
                            {
                                Data = res,
                                Code = Domain.Enums.Enums.ResponceCodes.BoolError,
                            };
                        }
                    }
                    else
                    {
                        return new BaseResponce<bool>()
                        {
                            Data = false,
                            Code = Domain.Enums.Enums.ResponceCodes.UserExist,
                        };
                    }
                }
                return new BaseResponce<bool>()
                {
                    Data = false,
                    Code = Domain.Enums.Enums.ResponceCodes.InvalidParameter,
                };
            }
            catch (Exception)
            {
                return new BaseResponce<bool>()
                {
                    Data = false,
                    Code = Domain.Enums.Enums.ResponceCodes.UnCatchedError,
                };
            }
        }
        public async Task<IBaseResponce<IEnumerable<Match>>> GetMatchesByUserIdAsync(long userId)
        {
            try
            {
                var matches = await rep.GetMatchesByUserId(userId);
                return new BaseResponce<IEnumerable<Match>>
                {
                    Data = matches,
                    Code = ResponceCodes.Ok
                };
            }
            catch (Exception)
            {
                return new BaseResponce<IEnumerable<Match>>
                {
                    Data = null,
                    Code = ResponceCodes.UnCatchedError
                };
            }
        }
        public async Task<IBaseResponce<IEnumerable<User>>> GetTopPlayersAsync(int count)
        {
            try
            {
                var players = await rep.GetTopPlayers(count);
                return new BaseResponce<IEnumerable<User>>
                {
                    Data = players,
                    Code = ResponceCodes.Ok
                };
            }
            catch (Exception)
            {
                return new BaseResponce<IEnumerable<User>>
                {
                    Data = null,
                    Code = ResponceCodes.UnCatchedError
                };
            }
        }

        public async Task<IBaseResponce<IEnumerable<User>>> GetAllAsync()
        {
            throw new NotImplementedException();
        }

        public async Task<IBaseResponce<User>> GetByEmailAsync(string email)
        {
            try
            {
                if (email != null)
                {
                    User user = await rep.GetByEmail(email);
                    if (user != null)
                    {
                        return new BaseResponce<User>()
                        {
                            Data = user,
                            Code = Domain.Enums.Enums.ResponceCodes.Ok,
                        };
                    }
                    else
                    {
                        return new BaseResponce<User>()
                        {
                            Data = null,
                            Code = Domain.Enums.Enums.ResponceCodes.UserDoesntExist,
                        };
                    }
                }
                return new BaseResponce<User>()
                {
                    Data = null,
                    Code = Domain.Enums.Enums.ResponceCodes.InvalidParameter,
                };
            }
            catch (Exception)
            {
                return new BaseResponce<User>()
                {
                    Data = null,
                    Code = Domain.Enums.Enums.ResponceCodes.UnCatchedError,
                };
            }
        }

        public async Task<IBaseResponce<User>> GetByEmailAndPassAsync(string email, string pass)
        {
            try
            {
                if (email != null)
                {
                    User user = await rep.GetByEmailAndPass(email, pass);
                    if (user != null)
                    {
                        return new BaseResponce<User>()
                        {
                            Data = user,
                            Code = Domain.Enums.Enums.ResponceCodes.Ok,
                        };
                    }
                    else
                    {
                        return new BaseResponce<User>()
                        {
                            Data = null,
                            Code = Domain.Enums.Enums.ResponceCodes.UserDoesntExist,
                        };
                    }
                }
                return new BaseResponce<User>()
                {
                    Data = null,
                    Code = Domain.Enums.Enums.ResponceCodes.InvalidParameter,
                };
            }
            catch (Exception)
            {
                return new BaseResponce<User>()
                {
                    Data = null,
                    Code = Domain.Enums.Enums.ResponceCodes.UnCatchedError,
                };
            }
        }

        public async Task<IBaseResponce<User>> GetByIdAsync(long id)
        {
            try
            {
                User user = await rep.SelectById(id);
                if (user != null)
                {
                    return new BaseResponce<User>()
                    {
                        Data = user,
                        Code = Domain.Enums.Enums.ResponceCodes.Ok,
                    };
                }
                else
                {
                    return new BaseResponce<User>()
                    {
                        Data = null,
                        Code = Domain.Enums.Enums.ResponceCodes.UserDoesntExist,
                    };
                }
            }
            catch (Exception)
            {
                return new BaseResponce<User>()
                {
                    Data = null,
                    Code = Domain.Enums.Enums.ResponceCodes.UnCatchedError,
                };
            }
        }

        public async Task<IBaseResponce<bool>> RemoveAsync(User entity)
        {
            throw new NotImplementedException();
        }

        public async Task<IBaseResponce<bool>> UpdateAsync(User entity)
        {
            try
            {
                if (entity != null)
                {
                    bool res = await rep.Update(entity);
                    return new BaseResponce<bool>()
                    {
                        Data = res,
                        Code = res ? Domain.Enums.Enums.ResponceCodes.Ok : Domain.Enums.Enums.ResponceCodes.BoolError,
                    };
                }
                return new BaseResponce<bool>()
                {
                    Data = false,
                    Code = Domain.Enums.Enums.ResponceCodes.InvalidParameter,
                };
            }
            catch (Exception)
            {
                return new BaseResponce<bool>()
                {
                    Data = false,
                    Code = Domain.Enums.Enums.ResponceCodes.UnCatchedError,
                };
            }
        }
    }
}
