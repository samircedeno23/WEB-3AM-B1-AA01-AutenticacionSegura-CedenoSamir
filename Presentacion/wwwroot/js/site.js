document.addEventListener('DOMContentLoaded',()=>{
  document.querySelectorAll('input[type="password"]').forEach(input=>{
    const wrap=document.createElement('div');wrap.className='password-wrap';input.before(wrap);wrap.append(input);
    const button=document.createElement('button');button.type='button';button.className='password-toggle';button.textContent='Mostrar';button.setAttribute('aria-pressed','false');button.setAttribute('aria-label','Mostrar '+(input.labels?.[0]?.textContent||'contraseña'));wrap.append(button);
    button.addEventListener('click',()=>{const show=input.type==='password';input.type=show?'text':'password';button.textContent=show?'Ocultar':'Mostrar';button.setAttribute('aria-pressed',String(show));button.setAttribute('aria-label',(show?'Ocultar ':'Mostrar ')+(input.labels?.[0]?.textContent||'contraseña'));});
  });
  document.querySelectorAll('form[method="post"]').forEach(form=>{
    const pwd=form.querySelector('input[name="Password"][autocomplete="new-password"]');const confirm=form.querySelector('input[name="Confirm"]');
    if(pwd){const box=document.createElement('div');box.className='password-rules';const tests=[['8 caracteres como mínimo',v=>v.length>=8],['Una mayúscula',v=>/[A-Z]/.test(v)],['Una minúscula',v=>/[a-z]/.test(v)],['Un número',v=>/[0-9]/.test(v)]];tests.forEach(([label])=>{const span=document.createElement('span');span.textContent=label;box.append(span);});pwd.closest('.field').append(box);const check=()=>{tests.forEach(([,test],i)=>box.children[i].classList.toggle('met',test(pwd.value)));if(confirm)confirm.setCustomValidity(confirm.value&&confirm.value!==pwd.value?'Las contraseñas no coinciden.':'');};pwd.addEventListener('input',check);confirm?.addEventListener('input',check);check();}
    form.querySelectorAll('input[data-val-required]').forEach(input=>{if(input.type!=='hidden'&&input.type!=='checkbox')input.required=true;});
    form.querySelectorAll('input[data-val-length-max]').forEach(input=>{if(input.type!=='hidden')input.maxLength=Number(input.dataset.valLengthMax);});
    form.addEventListener('submit',e=>{if(form.dataset.sending==='true'){e.preventDefault();return;}if(form.dataset.confirm&&!window.confirm(form.dataset.confirm)){e.preventDefault();return;}form.dataset.sending='true';form.querySelectorAll('button[type="submit"]').forEach(b=>{b.disabled=true;b.setAttribute('aria-busy','true');});});
  });
});
window.addEventListener('pageshow',e=>{
  if(e.persisted && document.body.dataset.requestMethod==='GET'){window.location.reload();return;}
  document.querySelectorAll('form[data-sending]').forEach(f=>{delete f.dataset.sending;f.querySelectorAll('button[aria-busy]').forEach(b=>{b.disabled=false;b.removeAttribute('aria-busy');});});
});
