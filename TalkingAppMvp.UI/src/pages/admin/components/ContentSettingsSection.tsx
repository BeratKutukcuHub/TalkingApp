import { useMemo, useState } from 'react';
import { Clock3, Plus, Trash2 } from 'lucide-react';
import { Button } from '../../../components/ui/button';
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from '../../../components/ui/card';
import { Input } from '../../../components/ui/input';
import { Textarea } from '../../../components/ui/textarea';

type CronPreset = 'every15' | 'every30' | 'daily';

type ScheduledBroadcast = {
  id: string;
  content: string;
  preset: CronPreset;
  minute: number;
  hour: number | null;
  cron: string;
};

const PRESET_LABELS: Record<CronPreset, string> = {
  every15: '15 dakikada 1',
  every30: '30 dakikada 1',
  daily: 'Gunde 1',
};

const buildCron = (preset: CronPreset, minute: number, hour: number | null) => {
  if (preset === 'every15') {
    return `${minute}/15 * * * *`;
  }
  if (preset === 'every30') {
    return `${minute}/30 * * * *`;
  }
  return `${minute} ${hour ?? 0} * * *`;
};

const ContentSettingsSection = () => {
  const [newWord, setNewWord] = useState('');
  const [blockedWords, setBlockedWords] = useState(['spamlink', 'toxicword', 'nsfw-tag']);

  const [preset, setPreset] = useState<CronPreset>('every15');
  const [minute, setMinute] = useState('5');
  const [hour, setHour] = useState('9');
  const [content, setContent] = useState('');
  const [error, setError] = useState('');
  const [scheduledBroadcasts, setScheduledBroadcasts] = useState<ScheduledBroadcast[]>([
    {
      id: 'sb-1',
      content: 'Hos geldin kampanyasi: yeni uyelere ilk mesaji gonder.',
      preset: 'every30',
      minute: 5,
      hour: null,
      cron: '5/30 * * * *',
    },
    {
      id: 'sb-2',
      content: 'Gunluk hatirlatma: mesajlasma kurallarini oku.',
      preset: 'daily',
      minute: 20,
      hour: 10,
      cron: '20 10 * * *',
    },
  ]);

  const addBlockedWord = () => {
    const value = newWord.trim().toLowerCase();
    if (!value || blockedWords.includes(value)) {
      return;
    }
    setBlockedWords((prev) => [value, ...prev]);
    setNewWord('');
  };

  const removeBlockedWord = (word: string) => {
    setBlockedWords((prev) => prev.filter((item) => item !== word));
  };

  const addBroadcast = () => {
    const parsedMinute = Number(minute);
    const parsedHour = Number(hour);

    if (!content.trim()) {
      setError('Mesaj icerigi bos olamaz.');
      return;
    }

    if (!Number.isInteger(parsedMinute) || parsedMinute < 0 || parsedMinute > 59) {
      setError('Dakika 0-59 arasinda olmalidir.');
      return;
    }

    if (preset === 'daily' && (!Number.isInteger(parsedHour) || parsedHour < 0 || parsedHour > 23)) {
      setError('Gunluk cron icin saat 0-23 arasinda olmalidir.');
      return;
    }

    if (scheduledBroadcasts.some((item) => item.minute === parsedMinute)) {
      setError('Ayni dakika icin ikinci cron olusturulamaz.');
      return;
    }

    const newSchedule: ScheduledBroadcast = {
      id: `sb-${Date.now()}`,
      content: content.trim(),
      preset,
      minute: parsedMinute,
      hour: preset === 'daily' ? parsedHour : null,
      cron: buildCron(preset, parsedMinute, preset === 'daily' ? parsedHour : null),
    };

    setScheduledBroadcasts((prev) => [newSchedule, ...prev]);
    setError('');
    setContent('');
  };

  const removeBroadcast = (id: string) => {
    setScheduledBroadcasts((prev) => prev.filter((item) => item.id !== id));
    setError('');
  };

  const occupiedMinutes = useMemo(() => scheduledBroadcasts.map((item) => item.minute).sort((a, b) => a - b), [scheduledBroadcasts]);

  return (
    <section className="h-full min-h-0 overflow-auto rounded-2xl border border-[#BFC9D1] bg-white p-2 sm:p-3 lg:overflow-hidden lg:p-4">
      <header className="mb-3">
        <p className="text-xs font-semibold uppercase tracking-[0.16em] text-[#25343F]/90">Icerik Yonetimi</p>
        <h2 className="mt-1 text-base font-semibold text-[#25343F] sm:text-lg lg:text-xl">Icerik Ayarlari</h2>
      </header>

      <div className="grid min-h-0 grid-cols-1 gap-2 lg:h-[calc(100%-56px)] lg:gap-3 xl:grid-cols-2">
        <Card className="min-h-0">
          <CardHeader className="pb-2">
            <CardTitle className="text-sm text-[#25343F]">Kelime Filtreleri</CardTitle>
            <CardDescription>Yasakli kelimeleri listeye ekleyip cikarabilirsiniz.</CardDescription>
          </CardHeader>
          <CardContent className="grid min-h-0 grid-rows-[auto_1fr] gap-3 pt-0 lg:h-[calc(100%-66px)]">
            <div className="flex items-center gap-2">
              <Input value={newWord} onChange={(event) => setNewWord(event.target.value)} placeholder="Yeni yasakli kelime..." />
              <Button onClick={addBlockedWord} className="h-9 gap-1 bg-[#25343F] text-[#EAEFEF] hover:bg-[#1f2d37]">
                <Plus size={14} />
                Ekle
              </Button>
            </div>
            <div className="min-h-0 space-y-2 overflow-y-auto pr-1">
              {blockedWords.map((word) => (
                <div key={word} className="flex items-center justify-between rounded-lg border border-[#BFC9D1]/80 bg-[#EAEFEF]/65 p-2">
                  <span className="text-sm text-[#25343F]">{word}</span>
                  <Button
                    onClick={() => removeBlockedWord(word)}
                    className="h-8 bg-[#FF9B51] px-3 text-xs text-[#25343F] hover:bg-[#f3a468]"
                  >
                    <Trash2 size={12} />
                  </Button>
                </div>
              ))}
            </div>
          </CardContent>
        </Card>

        <Card className="min-h-0">
          <CardHeader className="pb-2">
            <CardTitle className="text-sm text-[#25343F]">Kullanicilara Planli Mesaj Gonder</CardTitle>
            <CardDescription>Cron araligi secin, icerik yazin ve listeye ekleyin. Ayni dakika ikinci kez kullanilamaz.</CardDescription>
          </CardHeader>
          <CardContent className="grid min-h-0 grid-rows-[auto_1fr] gap-3 pt-0 lg:h-[calc(100%-66px)]">
            <div className="space-y-2 rounded-xl border border-[#BFC9D1]/80 bg-[#EAEFEF]/65 p-3">
              <div className="grid grid-cols-1 gap-2 sm:grid-cols-3">
                <label className="space-y-1">
                  <span className="text-xs font-semibold text-[#25343F]/85">Aralik</span>
                  <select
                    value={preset}
                    onChange={(event) => setPreset(event.target.value as CronPreset)}
                    className="h-9 w-full rounded-md border border-[#BFC9D1] bg-white px-2 text-xs text-[#25343F] outline-none"
                  >
                    <option value="every15">15 dakikada 1</option>
                    <option value="every30">30 dakikada 1</option>
                    <option value="daily">Gunde 1</option>
                  </select>
                </label>

                <label className="space-y-1">
                  <span className="text-xs font-semibold text-[#25343F]/85">Dakika (0-59)</span>
                  <Input type="number" min={0} max={59} value={minute} onChange={(event) => setMinute(event.target.value)} />
                </label>

                <label className="space-y-1">
                  <span className="text-xs font-semibold text-[#25343F]/85">Saat (gunde 1 icin)</span>
                  <Input type="number" min={0} max={23} value={hour} onChange={(event) => setHour(event.target.value)} disabled={preset !== 'daily'} />
                </label>
              </div>

              <label className="space-y-1">
                <span className="text-xs font-semibold text-[#25343F]/85">Mesaj Icerigi</span>
                <Textarea value={content} onChange={(event) => setContent(event.target.value)} className="min-h-[82px]" placeholder="Kullanicilara gidecek mesaji yazin..." />
              </label>

              <div className="flex flex-wrap items-center justify-between gap-2">
                <div className="text-[11px] text-[#25343F]/85">
                  Dolu dakikalar: {occupiedMinutes.length === 0 ? '-' : occupiedMinutes.join(', ')}
                </div>
                <Button onClick={addBroadcast} className="h-8 gap-1 bg-[#25343F] px-3 text-xs text-[#EAEFEF] hover:bg-[#1f2d37]">
                  <Plus size={12} />
                  Listeye Ekle
                </Button>
              </div>

              {error && <p className="text-xs font-semibold text-[#a33d11]">{error}</p>}
            </div>

            <div className="min-h-0 space-y-2 overflow-y-auto pr-1">
              {scheduledBroadcasts.map((item) => (
                <article key={item.id} className="rounded-lg border border-[#BFC9D1]/80 bg-white p-2">
                  <div className="flex items-start justify-between gap-2">
                    <div className="min-w-0">
                      <p className="text-xs font-semibold text-[#25343F]">{item.content}</p>
                      <p className="mt-1 inline-flex items-center gap-1 text-[11px] text-[#25343F]/80">
                        <Clock3 size={12} />
                        {PRESET_LABELS[item.preset]} | cron: {item.cron}
                      </p>
                    </div>
                    <Button onClick={() => removeBroadcast(item.id)} className="h-7 bg-[#FF9B51] px-2 text-[11px] text-[#25343F] hover:bg-[#f3a468]">
                      <Trash2 size={12} />
                    </Button>
                  </div>
                </article>
              ))}

              {scheduledBroadcasts.length === 0 && (
                <div className="rounded-lg border border-dashed border-[#BFC9D1] p-3 text-xs text-[#25343F]">Planlanmis mesaj bulunamadi.</div>
              )}
            </div>
          </CardContent>
        </Card>
      </div>
    </section>
  );
};

export default ContentSettingsSection;
