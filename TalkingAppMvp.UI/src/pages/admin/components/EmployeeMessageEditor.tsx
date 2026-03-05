import { useMemo, useState } from 'react';
import { Inbox } from 'lucide-react';
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from '../../../components/ui/card';
import EmployeeMessageComposer from './EmployeeMessageComposer';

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

const EmployeeMessageEditor = () => {
  const [messages, setMessages] = useState(INITIAL_MESSAGES);
  const [recipient, setRecipient] = useState('');
  const [subject, setSubject] = useState('');
  const [content, setContent] = useState('');

  const latestCount = useMemo(() => messages.length, [messages.length]);

  const handleSend = () => {
    if (!recipient.trim() || !subject.trim() || !content.trim()) {
      return;
    }

    const newMessage: EmployeeMessage = {
      id: `m-${Date.now()}`,
      from: `To: ${recipient.trim()}`,
      subject: subject.trim(),
      message: content.trim(),
      time: 'Simdi',
    };

    setMessages((prev) => [newMessage, ...prev]);
    setRecipient('');
    setSubject('');
    setContent('');
  };

  return (
    <section className="grid h-full min-h-0 grid-cols-1 gap-2 lg:gap-3 xl:grid-cols-[0.95fr_1.05fr]">
      <Card className="min-h-0 overflow-auto lg:overflow-hidden">
        <CardHeader className="border-b border-[#BFC9D1]/80 bg-[#EAEFEF]/65">
          <CardTitle className="flex items-center gap-2 text-[#25343F]">
            <Inbox size={16} />
            Calisan Mesajlari
          </CardTitle>
          <CardDescription>Toplam {latestCount} mesaj</CardDescription>
        </CardHeader>
        <CardContent className="min-h-0 overflow-y-auto p-2 sm:p-3 lg:h-[calc(100%-73px)]">
          <div className="space-y-2">
            {messages.map((item) => (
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

      <EmployeeMessageComposer
        recipient={recipient}
        subject={subject}
        content={content}
        onRecipientChange={setRecipient}
        onSubjectChange={setSubject}
        onContentChange={setContent}
        onSend={handleSend}
      />
    </section>
  );
};

export default EmployeeMessageEditor;

