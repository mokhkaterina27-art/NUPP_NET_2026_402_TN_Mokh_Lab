using GameOver.Common.Models;
using GameOver.Infrastructure.Models;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Serializers;

namespace GameOver.Nosql;

public static class MongoMappings
{
    private static readonly Lock RegisterLock = new();
    private static bool _registered;

    public static void Register()
    {
        lock (RegisterLock)
        {
            if (_registered)
            {
                return;
            }

            RegisterSerializer(new GuidSerializer(GuidRepresentation.Standard));
            RegisterSerializer(new DecimalSerializer(BsonType.Decimal128));
            RegisterSerializer(new DateTimeSerializer(DateTimeKind.Local));

            BsonClassMap.RegisterClassMap<ProductModel>(map =>
            {
                map.AutoMap();
                map.SetIsRootClass(true);
                map.UnmapMember(p => p.OrderItems);
                map.UnmapMember(p => p.WishlistItems);
            });
            BsonClassMap.RegisterClassMap<VideoGameModel>();
            BsonClassMap.RegisterClassMap<GameConsoleModel>();
            BsonClassMap.RegisterClassMap<PcComponentModel>();

            BsonClassMap.RegisterClassMap<PriceRecordModel>(map =>
            {
                map.AutoMap();
                map.UnmapMember(r => r.Product);
            });

            BsonClassMap.RegisterClassMap<CustomerModel>(map =>
            {
                map.AutoMap();
                map.UnmapMember(c => c.Orders);
            });

            BsonClassMap.RegisterClassMap<WishlistItemModel>(map =>
            {
                map.AutoMap();
                map.UnmapMember(w => w.Customer);
                map.UnmapMember(w => w.Product);
            });

            BsonClassMap.RegisterClassMap<OrderModel>(map =>
            {
                map.AutoMap();
                map.UnmapMember(o => o.Customer);
                map.MapMember(o => o.Status).SetSerializer(new EnumSerializer<OrderStatus>(BsonType.String));
                map.MapMember(o => o.Payment).SetIgnoreIfNull(true);
            });

            BsonClassMap.RegisterClassMap<OrderItemModel>(map =>
            {
                map.AutoMap();
                map.UnmapMember(i => i.Order);
                map.UnmapMember(i => i.Product);
            });

            BsonClassMap.RegisterClassMap<PaymentModel>(map =>
            {
                map.AutoMap();
                map.UnmapMember(p => p.Order);
            });

            _registered = true;
        }
    }

    private static void RegisterSerializer<TValue>(IBsonSerializer<TValue> serializer)
    {
        try
        {
            BsonSerializer.RegisterSerializer(serializer);
        }
        catch (BsonSerializationException)
        {
        }
    }
}
