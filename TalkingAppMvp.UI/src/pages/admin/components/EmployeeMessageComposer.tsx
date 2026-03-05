import { SendHorizontal } from 'lucide-react';
import { Button } from '../../../components/ui/button';
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from '../../../components/ui/card';
import { Input } from '../../../components/ui/input';
import { Textarea } from '../../../components/ui/textarea';

type EmployeeMessageComposerProps = {
  recipient: string;
  subject: string;
  content: string;
  onRecipientChange: (value: string) => void;
  onSubjectChange: (value: string) => void;
  onContentChange: (value: string) => void;
  onSend: () => void;
};

const EmployeeMessageComposer = ({
  recipient,
  subject,
  content,
  onRecipientChange,
  onSubjectChange,
  onContentChange,
  onSend,
}: EmployeeMessageComposerProps) => {
  return (
    <Card className="min-h-0 overflow-auto lg:overflow-hidden">
      <CardHeader className="border-b border-[#BFC9D1]/80 bg-[#EAEFEF]/65">
        <CardTitle className="flex items-center gap-2 text-[#25343F]">
          <SendHorizontal size={16} />
          Mesaj Gonder
        </CardTitle>
        <CardDescription>Calisanlara yonetsel bilgilendirme veya cevap gonderin.</CardDescription>
      </CardHeader>
      <CardContent className="space-y-2 p-2 sm:space-y-3 sm:p-4">
        <div className="space-y-1">
          <label className="text-xs font-semibold text-[#25343F]/90">Alici</label>
          <Input value={recipient} onChange={(event) => onRecipientChange(event.target.value)} placeholder="Orn: Ayse K. / Satis Ekibi" />
        </div>
        <div className="space-y-1">
          <label className="text-xs font-semibold text-[#25343F]/90">Konu</label>
          <Input value={subject} onChange={(event) => onSubjectChange(event.target.value)} placeholder="Mesaj konusu" />
        </div>
        <div className="space-y-1">
          <label className="text-xs font-semibold text-[#25343F]/90">Mesaj</label>
          <Textarea
            className="min-h-[108px] resize-none sm:min-h-[132px]"
            value={content}
            onChange={(event) => onContentChange(event.target.value)}
            placeholder="Mesajinizi yazin..."
          />
        </div>
        <Button onClick={onSend} className="w-full bg-[#25343F] px-3 py-2 text-xs text-[#EAEFEF] hover:bg-[#1e2a33] sm:px-4 sm:py-2.5 sm:text-sm">
          Gonder
        </Button>
      </CardContent>
    </Card>
  );
};

export default EmployeeMessageComposer;

