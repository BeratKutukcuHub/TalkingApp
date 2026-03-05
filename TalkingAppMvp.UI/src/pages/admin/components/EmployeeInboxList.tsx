import { Inbox } from 'lucide-react';
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from '../../../components/ui/card';

type EmployeeMessage = {
  id: string;
  from: string;
  subject: string;
  message: string;
  time: string;
};

const INITIAL_MESSAGES: EmployeeMessage[] = [
  {
    id: 'm-1',
    from: 'Ayse K.',
    subject: 'Satis raporu',
    message: 'Guncel satis raporunu yonetime iletebilir miyiz?',
    time: '09:14',
  },
  {
    id: 'm-2',
    from: 'Mert Y.',
    subject: 'Moderasyon talebi',
    message: 'Raporlanan icerikler icin ek filtre acabilir misiniz?',
    time: '08:42',
  },
  {
    id: 'm-3',
    from: 'Zehra T.',
    subject: 'Plan gecis sorusu',
    message: 'Kurumsal plana gecis adimlarini netlestirelim.',
    time: 'Dun',
  },
];

const EmployeeInboxList = () => {
  return (
    <Card className="h-full min-h-0 overflow-auto lg:overflow-hidden">
      <CardHeader className="border-b border-[#BFC9D1]/80 bg-[#EAEFEF]/65">
        <CardTitle className="flex items-center gap-2 text-[#25343F]">
          <Inbox size={16} />
          Calisan Mesajlari
        </CardTitle>
        <CardDescription>Toplam {INITIAL_MESSAGES.length} mesaj</CardDescription>
      </CardHeader>
      <CardContent className="min-h-0 overflow-y-auto p-2 sm:p-3 lg:h-[calc(100%-73px)]">
        <div className="space-y-2">
          {INITIAL_MESSAGES.map((item) => (
            <article key={item.id} className="rounded-lg border border-[#BFC9D1]/85 bg-[#EAEFEF]/75 p-3">
              <div className="flex items-start justify-between gap-2">
                <p className="text-xs font-semibold text-[#25343F]">{item.from}</p>
                <span className="text-[11px] text-[#25343F]">{item.time}</span>
              </div>
              <p className="mt-1 text-sm font-semibold text-[#25343F]">{item.subject}</p>
              <p className="mt-1 text-xs text-[#25343F]/90">{item.message}</p>
            </article>
          ))}
        </div>
      </CardContent>
    </Card>
  );
};

export default EmployeeInboxList;

