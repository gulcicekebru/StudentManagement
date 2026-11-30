using Microsoft.AspNetCore.Components;
using StudentManagement.Models;

namespace StudentManagement.Services
{
    public class NotificationService
    {
        //notification listesi tutulacak
        //listeye yeni notification eklenecek
        //liste değişince abonelere haber vermek
        //liste boşaltma 

        private readonly List<Notification> _notificationList = new();

        //IReadOnlyList -> okunabilir, değiştirilemez bu listede add remove vs hiçbir işlem yapılmayacak.
        //dışarıdan bu gibi işlemlere izin vermemek için içerideki private liste üzerinden işlem  yapıyoruz.

        public IReadOnlyList<Notification> NotificationList => _notificationList.AsReadOnly();

        public event Action? NotificationAction;

        public void AddNotification(Notification notification)
        {
            if(notification != null)
            {
                _notificationList.Add(notification);
                NotificationAction?.Invoke();
            }
            
        }

        public void RemoveNotification(Notification notification)
        {
            // Remove metodu notification listede mi kontrolü yapıyor, o yüzden direkt if içine ekledik.
            if (notification != null && _notificationList.Remove(notification)) 
            {
                NotificationAction?.Invoke();               
            }
        }


    }
}
