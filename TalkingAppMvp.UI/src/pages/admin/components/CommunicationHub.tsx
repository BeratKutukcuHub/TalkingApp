import { useState } from 'react';
import { ArrowLeft } from 'lucide-react';
import { Button } from '../../../components/ui/button';
import CommunicationMenu from './CommunicationMenu';
import EmployeeInboxList from './EmployeeInboxList';
import EmployeeMessageComposer from './EmployeeMessageComposer';

type CommunicationView = 'menu' | 'inbox' | 'compose';

const CommunicationHub = () => {
  const [view, setView] = useState<CommunicationView>('menu');
  const [recipient, setRecipient] = useState('');
  const [subject, setSubject] = useState('');
  const [content, setContent] = useState('');

  const handleSend = () => {
    if (!recipient.trim() || !subject.trim() || !content.trim()) {
      return;
    }
    setRecipient('');
    setSubject('');
    setContent('');
    setView('menu');
  };

  if (view === 'inbox') {
    return (
      <section className="h-full min-h-0 space-y-2 overflow-auto lg:overflow-hidden">
        <Button onClick={() => setView('menu')} className="h-8 bg-[#EAEFEF] px-2.5 text-xs text-[#25343F] hover:bg-[#BFC9D1]/60 sm:h-9 sm:px-3 sm:text-sm">
          <ArrowLeft size={14} className="mr-2" />
          Geri
        </Button>
        <div className="min-h-0 lg:h-[calc(100%-44px)]">
          <EmployeeInboxList />
        </div>
      </section>
    );
  }

  if (view === 'compose') {
    return (
      <section className="h-full min-h-0 space-y-2 overflow-auto lg:overflow-hidden">
        <Button onClick={() => setView('menu')} className="h-8 bg-[#EAEFEF] px-2.5 text-xs text-[#25343F] hover:bg-[#BFC9D1]/60 sm:h-9 sm:px-3 sm:text-sm">
          <ArrowLeft size={14} className="mr-2" />
          Geri
        </Button>
        <div className="min-h-0 lg:h-[calc(100%-44px)]">
          <EmployeeMessageComposer
            recipient={recipient}
            subject={subject}
            content={content}
            onRecipientChange={setRecipient}
            onSubjectChange={setSubject}
            onContentChange={setContent}
            onSend={handleSend}
          />
        </div>
      </section>
    );
  }

  return <CommunicationMenu onInboxClick={() => setView('inbox')} onComposeClick={() => setView('compose')} />;
};

export default CommunicationHub;
