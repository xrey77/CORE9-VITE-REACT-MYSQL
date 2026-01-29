using AutoMapper;
using core9_mysql.Entities;
using core9_mysql.dto;

namespace core9_mysql.Helpers;

public class AutoMapperProfile : Profile
{
    public AutoMapperProfile()
    {
        CreateMap<User, UserModel>();
        CreateMap<UserRegister, User>();
        CreateMap<UserLogin, User>();
        CreateMap<UserUpdate, User>();
        CreateMap<UserPasswordUpdate, User>();
        CreateMap<Product, ProductModel>();
        CreateMap<ProductModel, Product>();

    }
}
    

