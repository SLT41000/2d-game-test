"""Bake the short bilingual labels with Pango/HarfBuzz; IMGUI does not shape Thai."""
from pathlib import Path
import subprocess
root = Path(__file__).resolve().parents[1] / 'Assets/Emberwatch/Resources/Emberwatch/SettingsText'
root.mkdir(parents=True, exist_ok=True)
for key, text in {'pud-prompt':'[ E ]  คุยกับยายพุด','pud-one':'ได้ยินไหมริน?\nระฆังเสียงแหบนั่นเรือตาเอ็ง','pud-two':'เสียงคนอื่นยังมาไม่ครบ\nอย่าเพิ่งตอบไฟแทนเขา'}.items():
    subprocess.run(['pango-view','-q','--pixels','--language=th','--font=Thonburi 32','--align=center','--margin=0','--background=transparent','--foreground=white','-t',text,'-o',str(root/(key+'.png'))],check=True)
for key, text in {'title':'ตั้งค่า','lang-th':'ภาษา: ไทย  /  English','lang-en':'Language: English  /  ไทย','sound':'ระดับเสียง','tips':'คำแนะนำการเดินและกระโดด','on':'เปิด','off':'ปิด','back':'กลับ  [Esc]'}.items():
    font = 'Thonburi Bold 48' if key=='title' else 'Thonburi 36'
    subprocess.run(['pango-view','-q','--pixels','--language=th','--font='+font,'--margin=0','--background=transparent','--foreground=white','-t',text,'-o',str(root/(key+'.png'))],check=True)
