# MCERP Enterprise

تطبيق سطح مكتب مبني بـ C# وWinForms على `.NET 10`، ومصمم للعمل مع SQL Server.  
نقطة التشغيل الحالية في التطبيق تبدأ من النموذج `frmSoldiers`.

## نظرة عامة

المستودع يحتوي على:

- ملف الحل `MCERP Enterprise.slnx`
- مشروع الواجهة `MCERP/MCERP.csproj`
- نماذج WinForms داخل مجلد `MCERP/Forms`
- ملفات قاعدة البيانات داخل `MCERP/Data`
- ملفات مساعدة وموارد المشروع داخل مجلدات `Helpers` و`Properties`

## المتطلبات

- Windows
- Visual Studio مع دعم WinForms
- `.NET 10 SDK`
- SQL Server أو SQL Server Express

## تشغيل المشروع

1. افتح الملف `MCERP Enterprise.slnx` في Visual Studio.
2. استعد الحزم المطلوبة للمشروع.
3. تأكد من توفر SQL Server.
4. شغّل التطبيق من Visual Studio.

## قاعدة البيانات

يحتوي مجلد `MCERP/Data` على سكربت قاعدة البيانات:

- `MCERP/Data/MCERP_DB.sql`

هذا الملف مخصص لإنشاء وتحديث قاعدة البيانات على SQL Server.  
يوجد أيضًا ملف ملاحظات داخل نفس المجلد باسم `قاعدة بيانات.txt`.

## هيكل المشروع

- `MCERP/Program.cs` نقطة بدء التطبيق
- `MCERP/Forms/` نماذج الواجهة
- `MCERP/Data/` سكربتات وملاحظات قاعدة البيانات
- `MCERP/Helpers/` الدوال والمساعدات
- `MCERP/Properties/` الموارد والإعدادات

## ملاحظات

- لا ترفع ملفات `bin/` و`obj/` إلى Git.
- احتفظ ببيانات الاتصال وكلمات المرور في إعدادات محلية غير مرفوعة إلى المستودع.
- ملفات SQL Scripts تبقى مرفوعة لأنها جزء من المصدر.
