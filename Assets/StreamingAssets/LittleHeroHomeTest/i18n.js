'use strict';
// Presentation-only localization: saved names and identifiers stay intact.
window.I18n=(()=>{
let language='fa';try{language=localStorage.getItem('little-hero-language')==='en'?'en':'fa'}catch{}
const pairs=`خانه قهرمان کوچولو|Little Hero Home
اتاق خواب|Bedroom
حمام|Bathroom
نشیمن|Living room
آشپزخانه|Kitchen
میز مطالعه|Study
ستاره|stars
موجودی ستاره|Star balance
خانه|Home
کارهای امروز|Today's tasks
جوایز|Rewards
والدین|Parents
تیم سازنده|Meet the team
محمد حسین کریمی افلاک|Mohammad Hossein Karimi Aflak
ایمان کریمی افلاک|Iman Karimi Aflak
مهندس کامپیوتر|Computer engineer
دانشگاه آزاد، واحد همدان|Islamic Azad University, Hamedan
کارشناسی علوم ورزشی|BSc in Sports Science
دانشگاه شهید رجایی|Shahid Rajaee University
بازگشت|Back
دوست کوچولوت رو انتخاب کن!|Choose your little friend!
دختر|Girl
پسر|Boy
اسم دوست کوچولو|Your little friend's name
رمز چهاررقمی والدین|4-digit parent PIN
رمز برای ورود به بخش والدین است.|This PIN keeps the parent area just for grown-ups.
بریم خونه!|Let's go home!
خانه عروسکی|Dollhouse
نمای خانه|Our home
وقت یه خواب شیرینه!|Time for sweet dreams!
کمکم می‌کنی اتاقم مرتب بشه؟|Will you help me tidy my room?
چقدر اتاقم قشنگ شد!|My room looks lovely!
آماده خواب|Ready for bed
مرتب کردن تخت|Make the bed
جمع کردن اسباب‌بازی|Put toys away
جمع کردن اسباب‌بازی‌ها|Put toys away
جمع کردن لباس|Put clothes away
آماده شدن برای خواب|Get ready for bed
لبخند تمیز و قشنگ!|A bright, shiny smile!
مسواکم کجاست؟|Where's my toothbrush?
مسواک زدن|Brush your teeth
چه داستان قشنگی!|What a lovely story!
یه کتاب با هم بخونیم؟|Shall we read together?
کتاب خواندن|Read a book
چه خوب تمرین کردیم!|Great practice today!
وقت تمرین کردنه!|Let's learn something new!
مطالعه و تمرین|Study and practice
ممنون از کمکت!|Thanks for helping!
ظرف‌ها رو جمع کنیم؟|Shall we clear the dishes?
جمع کردن ظرف‌ها|Clear the dishes
نوازش گربه|Pet the cat
بریم اتاق خواب|Visit the bedroom
بازگشت به خانه|Back home
من هم انجام دادم!|I did it too!
به خانه کوچولوت خوش اومدی.|Welcome to your little home.
روی وسایل اتاق بزن و کمک کن.|Tap something in the room to help.
حالا نوبت توئه؛ کار واقعی‌ات را انجام بده.|Your turn! Try the task in real life.
اول به دوست کوچولوت کمک کن.|Help your little friend first.
شروع تایمر|Start timer
آماده|Ready
نوبت توئه|Your turn
منتظر والدین|Waiting for a parent
آفرین! انجام شد|Well done!
لغو شده|Cancelled
انجام دادم!|I did it!
منتظر تأیید|Waiting for approval
انجام شد|Done
قدم‌های کوچیک، کارهای بزرگ!|Little steps, big achievements!
امروز کاری نداریم.|No tasks for today.
نمایش|View
دوباره|Play again
بریم!|Let's go!
جوایز من|My rewards
درخواست‌های من|My requests
هنوز جایزه‌ای درخواست نکردی.|Your reward requests will appear here.
منتظر تحویل|Waiting for delivery
تحویل شد|Delivered
لغو شد|Cancelled
ورود والدین|Parent sign-in
رمز چهاررقمی|4-digit PIN
ورود|Sign in
پنل والدین|Parent area
خروج|Lock
تأیید|Approve
انجام مجدد|Try again
درخواستی در انتظار نیست.|Nothing waiting for approval.
مدیریت مسئولیت‌ها|Manage tasks
ویرایش|Edit
غیرفعال|Inactive
مسئولیت جدید|Add a task
ستاره‌ها و تاریخچه|Stars and history
ستاره تشویقی|Bonus stars
افزودن|Add
مدیریت جوایز|Manage rewards
جایزه جدید|Add a reward
درخواست‌های منتظر تحویل|Rewards to deliver
لغو|Cancel
درخواستی نیست.|No pending requests.
کودک و رمز ورود|Child and PIN
نام|Name
شخصیت|Character
رمز جدید (اختیاری)|New PIN (optional)
ذخیره|Save
صدا و ذخیره‌سازی|Sound and backups
موسیقی|Music
افکت صدا|Sound effects
تهیه پشتیبان|Download backup
بازیابی فایل JSON|Restore a JSON backup
شروع بازی از اول|Start a new game
همه اطلاعات کودک، ستاره‌ها، مسئولیت‌ها، جوایز و تنظیمات پاک می‌شوند و بازی به صفحه انتخاب شخصیت برمی‌گردد.|This clears the child profile, stars, tasks, rewards and settings, then returns to character selection.
شروع دوباره بازی|Reset game
مسئولیت|Task
نام مسئولیت|Task name
فعالیت تصویری آماده بازی|Built-in activity with a room animation
مسئولیت اختصاصی: کودک پس از انجام کار واقعی، از بخش کارهای امروز دکمه انجام دادم را می‌زند.|Custom task: after doing it in real life, your child can tap “I did it!” in Today's tasks.
ستاره هر نوبت|Stars each time
دفعات در روز|Times per day
تایمر اختیاری (دقیقه)|Optional timer (minutes)
روزها|Days
شنبه|Saturday
یکشنبه|Sunday
دوشنبه|Monday
سه‌شنبه|Tuesday
چهارشنبه|Wednesday
پنجشنبه|Thursday
جمعه|Friday
فعال|Active
نیاز به تأیید والدین|Parent approval required
بستن|Close
جایزه|Reward
قیمت هر عدد|Stars per item
تصویر جایزه|Reward picture
بستنی|Ice cream
کتاب|Book
اسباب‌بازی|Toy
گردش خانوادگی|Family outing
گردش|Outing
عکس دلخواه از گالری|Choose your own photo
پیش‌نمایش عکس|Photo preview
انتخاب عکس از گالری|Choose a photo
عکس را انتخاب کنید، کادر مربع را تنظیم کنید و برش را تأیید کنید.|Choose a photo, adjust the square frame, then apply the crop.
پیش‌نمایش برش مربع|Square crop preview
برای جابه‌جایی، عکس را با انگشت یا ماوس بکشید.|Drag the photo with your finger or mouse to position it.
بزرگ‌نمایی|Zoom
جابه‌جایی افقی|Horizontal position
جابه‌جایی عمودی|Vertical position
تأیید برش|Apply crop
لغو برش|Cancel crop
آفرین قهرمان کوچولو!|Well done, little hero!
حالا نوبت توئه؛ کار واقعی خودت رو انجام بده.|Your turn! Do your task in real life.
چه کمک خوبی کردی!|You were a wonderful helper!
ادامه|Keep playing
با هم انجامش می‌دیم!|Let's do it together!
منتظر تأیید والدین|Waiting for a parent's approval
می‌تونی برای سرگرمی دوباره انجام بدی.|You can play this activity again for fun.
زمان تمام شد|Time's up!
دوست کوچولوت داره کارش رو انجام می‌ده.|Your little friend is busy. Just a moment!
گربه کوچولو خوشحال شد!|One happy little cat!
آفرین! ستاره‌هات اضافه شد.|Well done! Your stars are ready.
درخواست جایزه|Request a reward
درخواست|Request
نه، فعلاً|Maybe later
درخواست ثبت شد.|Reward requested.
ثبت شد.|Saved.
بازی از اول شروع شود؟|Start a new game?
همه ستاره‌ها، درخواست‌ها، تاریخچه، نام، شخصیت، رمز والدین و تنظیمات پاک می‌شوند. این کار قابل بازگشت نیست؛ بهتر است ابتدا پشتیبان بگیرید.|All stars, requests, history, profile, parent PIN and settings will be cleared. This cannot be undone. Download a backup first.
بله، شروع از اول|Yes, reset game
بازی آماده شروع دوباره است.|Ready for a fresh start!
رمز اشتباه است.|That PIN doesn't match. Try again.
ستاره تشویقی ثبت شد.|Bonus stars added.
ذخیره شد.|Saved.
نام لازم است.|Please enter a name.
ابتدا برش عکس را تأیید یا لغو کنید.|Apply or cancel the photo crop first.
ابتدا عکس جایزه را انتخاب و برش را تأیید کنید.|Choose a reward photo and apply the crop first.
اطلاعات فعلی با پشتیبان جایگزین شود؟|Replace the current game with this backup?
بازیابی شد.|Backup restored.
فایل پشتیبان نامعتبر است.|This backup file is not valid.
خطایی پیش آمد.|Something went wrong. Please try again.
باز کردن عکس ممکن نشد؛ یک عکس JPG یا PNG دیگر انتخاب کنید.|Couldn't open this photo. Try another JPG or PNG.
حجم عکس زیاد است.|This photo is too large.
برش عکس آماده است؛ جایزه را ذخیره کنید.|Photo ready. Save the reward to keep it.
ساختار فایل نامعتبر است.|Invalid backup structure.
پروفایل نامعتبر است.|Invalid profile.
تراکنش نامعتبر است.|Invalid transaction.
مسئولیت نامعتبر است.|Invalid task.
شناسه مسئولیت تکراری است.|Duplicate task identifier.
شناسه جایزه تکراری است.|Duplicate reward identifier.
روز نامعتبر است.|Invalid day.
جایزه نامعتبر است.|Invalid reward.
تصویر جایزه نامعتبر است.|Invalid reward photo.
تصویر جایزه لازم است.|A reward photo is required.
درخواست نامعتبر است.|Invalid request.
هزینه نامعتبر است.|Invalid cost.
سابقه نامعتبر است.|Invalid history entry.
وضعیت خانه نامعتبر است.|Invalid room state.
تنظیم صدا نامعتبر است.|Invalid volume setting.
تایمر نامعتبر است.|Invalid timer.
موجودی نامعتبر است.|Invalid star balance.
جایزه در دسترس نیست.|This reward is unavailable.
ستاره کافی نیست.|You need more stars for this reward.
رمز باید چهار رقم باشد.|The PIN must contain four digits.
یک تایمر دیگر فعال است.|Another timer is already running.
عدد واردشده معتبر نیست.|Please enter a valid number.
تشویق والدین|Parent bonus
حجم عکس نباید بیشتر از ۳۰ مگابایت باشد.|Choose a photo smaller than 30 MB.
تصویر نامعتبر است.|This image is not valid.
قهرمان|Little hero
کمک کردن در خانه|Help at home
مرتب کردن اتاق|Tidy the room`.split('\n').map(line=>line.split('|'));
const messages=Object.fromEntries(pairs);
function t(value){if(language!=='en')return String(value);let s=String(value),trim=s.trim();if(messages[trim])return s.replace(trim,messages[trim]);const patterns=[[/^([\d,]+) از ([\d,]+) کار$/,'$1 of $2 tasks'],[/^([\d,]+) ستاره قابل استفاده$/,'$1 stars available'],[/^([\d,]+) ستاره برای درخواست‌ها کنار گذاشته شده\.$/,'$1 stars reserved for requests.'],[/^([\d,]+) هر عدد$/,'$1 each'],[/^تأیید مسئولیت‌ها \(([\d,]+)\)$/,'Task approvals ($1)'],[/^موجودی کل: ([\d,]+) · رزرو: ([\d,]+)$/,'Total: $1 · Reserved: $2'],[/^در انتظار تأیید: ([\d,]+) ستاره$/,'Awaiting approval: $1 stars'],[/^درخواست · ([\d,]+)$/,'Request · $1'],[/^هزینه: ([\d,]+) ستاره$/,'Cost: $1 stars'],[/^خانه قهرمان کوچولو · نسخه .+$/,'Little Hero Home · v1.9']];for(const [re,out]of patterns)if(re.test(trim))return s.replace(trim,trim.replace(re,out));if(trim.startsWith('ذخیره‌سازی در دسترس نیست:'))return s.replace('ذخیره‌سازی در دسترس نیست:', 'Storage is unavailable:');if(/^سلام /.test(trim))return s.replace('سلام ','Hello, ');return s.replace(/ستاره/g,'stars');}
function apply(root){if(language!=='en')return;const walk=document.createTreeWalker(root,NodeFilter.SHOW_TEXT);let n;while(n=walk.nextNode()){if(n.parentElement?.closest('[data-user-content],script,style,textarea'))continue;n.nodeValue=t(n.nodeValue)}for(const el of root.querySelectorAll('[placeholder],[aria-label],[alt]')){if(el.closest('[data-user-content]'))continue;for(const attr of ['placeholder','aria-label','alt'])if(el.hasAttribute(attr))el.setAttribute(attr,t(el.getAttribute(attr)))}}
function html(value){const template=document.createElement('template');template.innerHTML=value;apply(template.content);return template.innerHTML}
function sync(){document.documentElement.lang=language;document.documentElement.dir=language==='en'?'ltr':'rtl';document.title=language==='en'?'Little Hero Home':'خانه قهرمان کوچولو';const manifest=document.querySelector('link[rel=manifest]');if(manifest)manifest.href=language==='en'?'manifest-en.webmanifest':'manifest.webmanifest'}
function set(value){language=value==='en'?'en':'fa';try{localStorage.setItem('little-hero-language',language)}catch{}sync()}
sync();return {t,html,apply,set,get language(){return language},get locale(){return language==='en'?'en-US':'fa-IR'}};
})();
