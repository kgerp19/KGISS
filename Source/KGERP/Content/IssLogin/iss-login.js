(function(){
  var T={
    en:{idHint:'Enter your employee ID',pwHint:'Enter your password',show:'Show password',hide:'Hide password',busy:'Logging in',
      needBoth:'Enter your employee ID and password.',needId:'Enter your employee ID.',needPw:'Enter your password.',caps:'Caps Lock is on.',demo:'Design preview: connect this form to your ERP login to sign in.'},
    bn:{company:'বন্ধন জেনেটিক্স লিমিটেড',slogan:'গড়ছি সুন্দর আগামী',eyebrow:'স্মার্ট কৃষি, সংযুক্ত ব্যবসা',product:'ইন্টিগ্রেটেড সিড সফটওয়্যার',tagline:'বীজ ব্যবসার স্মার্ট ইআরপি',
      lead:'উৎপাদন ও প্রক্রিয়াজাতকরণ থেকে মজুদ, বিতরণ ও বিক্রয় পর্যন্ত আপনার পুরো বীজ ব্যবসা এক জায়গা থেকে পরিচালনা করুন।',
      hello:'KG-ISS-এ স্বাগতম',id:'কর্মচারী আইডি',pw:'পাসওয়ার্ড',idHint:'কর্মচারী আইডি লিখুন',pwHint:'পাসওয়ার্ড লিখুন',remember:'আমাকে মনে রাখুন',forgot:'পাসওয়ার্ড ভুলে গেছেন?',login:'লগইন',
      only:'শুধু অনুমোদিত কর্মীদের জন্য',by:'তৈরি করেছে',t1:'বীজ উৎপাদন',t2:'প্রক্রিয়াজাতকরণ ও প্যাকেজিং',t3:'মজুদ ব্যবস্থাপনা',t4:'বিতরণ ও বিক্রয়',
      f1:'নিরাপদ ও নির্ভরযোগ্য',f2:'২৪/৭ সাপোর্ট',f3:'এন্টারপ্রাইজ গ্রেড ইআরপি',copy:'© '+String(new Date().getFullYear()).replace(/\d/g,function(d){return '০১২৩৪৫৬৭৮৯'[d]})+' বন্ধন জেনেটিক্স লিমিটেড',ver:'সংস্করণ ১.০.০',
      show:'পাসওয়ার্ড দেখুন',hide:'পাসওয়ার্ড লুকান',busy:'লগইন হচ্ছে',needBoth:'কর্মচারী আইডি ও পাসওয়ার্ড লিখুন।',needId:'কর্মচারী আইডি লিখুন।',needPw:'পাসওয়ার্ড লিখুন।',caps:'Caps Lock চালু আছে।',demo:'এটি ডিজাইন প্রিভিউ। লগইন করতে ফর্মটি আপনার ইআরপির সাথে সংযুক্ত করুন।'}
  };
  var $=function(i){return document.getElementById(i)},lang='en',form=$('loginForm'),id=$('employeeId'),pw=$('password'),note=$('note'),go=$('go'),eye=$('eye');
  document.querySelectorAll('[data-t]').forEach(function(e){if(!(e.dataset.t in T.en))T.en[e.dataset.t]=e.textContent});
  function t(k){return T[lang][k]||T.en[k]}
  function setLang(l,keepNote){lang=T[l]?l:'en';document.documentElement.lang=lang;$('language').value=lang;
    document.querySelectorAll('[data-t]').forEach(function(e){e.textContent=t(e.dataset.t)});
    document.querySelectorAll('[data-p]').forEach(function(e){e.placeholder=t(e.dataset.p)});
    eye.setAttribute('aria-label',t(pw.type==='password'?'show':'hide'));if(!keepNote)say('');
    try{localStorage.setItem('kgiss-lang',lang)}catch(e){}}
  function say(m,info){note.textContent=m;note.classList.toggle('info',!!info)}
  function bad(el,b){el.parentNode.classList.toggle('bad',b);el.setAttribute('aria-invalid',b)}
  $('language').addEventListener('change',function(e){setLang(e.target.value)});
  eye.addEventListener('click',function(){var s=pw.type==='password';pw.type=s?'text':'password';eye.setAttribute('aria-pressed',s);eye.setAttribute('aria-label',t(s?'hide':'show'))});
  [id,pw].forEach(function(el){el.addEventListener('input',function(){bad(el,false);say('')})});
  pw.addEventListener('keyup',function(e){if(e.getModifierState&&e.key!=='Enter'){if(e.getModifierState('CapsLock'))say(t('caps'),true);else if(note.classList.contains('info'))say('')}});
  form.addEventListener('submit',function(e){
    var a=!id.value.trim(),b=!pw.value;bad(id,a);bad(pw,b);
    if(a||b){e.preventDefault();say(t(a&&b?'needBoth':a?'needId':'needPw'));(a?id:pw).focus();return}
    say('');
    go.disabled=true;$('goText').textContent=t('busy');
  });
  window.addEventListener('pageshow',function(){go.disabled=false;$('goText').textContent=t('login')});
  var saved='en';try{saved=localStorage.getItem('kgiss-lang')||'en'}catch(e){}
  if(saved!=='en')setLang(saved,true);
  if(note.textContent.trim())(id.value?pw:id).focus();
})();
