import { useMemo, useState } from 'react';
import { CalendarDays, Download, FileSpreadsheet, FileText, LoaderCircle } from 'lucide-react';
import { Button } from '../../../components/ui/button';
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from '../../../components/ui/card';
import { Input } from '../../../components/ui/input';
import { useManagedTimeout } from '../../../hooks/useManagedTimeout';

type ReportFormat = 'pdf' | 'excel';
type ReportStatus = 'idle' | 'checking' | 'ready';

const ReportsSection = () => {
  const [format, setFormat] = useState<ReportFormat>('pdf');
  const currentYear = new Date().getFullYear();
  const maxAllowedDate = `${currentYear}-12-31`;
  const today = new Date().toISOString().slice(0, 10);
  const initialDate = today > maxAllowedDate ? maxAllowedDate : today;
  const [selectedDate, setSelectedDate] = useState(initialDate);
  const [status, setStatus] = useState<ReportStatus>('idle');
  const { schedule } = useManagedTimeout();

  const selectedLabel = useMemo(() => selectedDate, [selectedDate]);

  const checkReportReady = () => {
    setStatus('checking');
    schedule(() => {
      setStatus('ready');
    }, 900);
  };

  const handleDownload = () => {
    if (status !== 'ready') return;
    const fileName = `report-${selectedLabel}.${format === 'pdf' ? 'pdf' : 'xlsx'}`;
    console.log(`Download prepared: ${fileName}`);
  };

  return (
    <section className="h-full min-h-0 overflow-auto rounded-2xl border border-[#BFC9D1] bg-white p-2 sm:p-3 lg:overflow-hidden lg:p-4">
      <header className="mb-3">
        <p className="text-xs font-semibold uppercase tracking-[0.16em] text-[#25343F]/90">Rapor Merkezi</p>
        <h2 className="mt-1 text-base font-semibold text-[#25343F] sm:text-lg lg:text-xl">Event ve Servis Raporlari</h2>
      </header>

      <div className="grid min-h-0 grid-cols-1 gap-2 lg:h-[calc(100%-56px)] lg:gap-3 lg:grid-cols-[0.95fr_1.05fr]">
        <Card>
          <CardHeader className="pb-2">
            <CardTitle className="text-sm text-[#25343F]">Rapor Parametreleri</CardTitle>
            <CardDescription>Analytics, Message, Order ve Notification eventleri icin rapor olusturun.</CardDescription>
          </CardHeader>
          <CardContent className="space-y-3 pt-0">
            <div className="rounded-xl border border-[#BFC9D1]/80 bg-[#EAEFEF]/70 p-3">
              <p className="mb-2 text-xs font-semibold text-[#25343F]/85">Tarih Secimi (Calendar)</p>
              <div className="relative">
                <CalendarDays size={14} className="pointer-events-none absolute left-3 top-1/2 -translate-y-1/2 text-[#25343F]/90" />
                <Input
                  type="date"
                  className="pl-8"
                  value={selectedDate}
                  max={maxAllowedDate}
                  onChange={(event) => setSelectedDate(event.target.value)}
                />
              </div>
              <p className="mt-2 text-[11px] text-[#25343F]/90">Not: {currentYear + 1} ve sonrasi tarihler secilemez.</p>
            </div>

            <div className="rounded-xl border border-[#BFC9D1]/80 bg-[#EAEFEF]/70 p-3">
              <p className="mb-2 text-xs font-semibold text-[#25343F]/85">Export Formati</p>
              <div className="grid grid-cols-1 gap-2 sm:grid-cols-2">
                <Button
                  onClick={() => setFormat('pdf')}
                  className={`justify-center gap-2 ${format === 'pdf' ? 'bg-[#25343F] text-[#EAEFEF]' : 'bg-white text-[#25343F] hover:bg-[#EAEFEF]'}`}
                >
                  <FileText size={14} />
                  PDF
                </Button>
                <Button
                  onClick={() => setFormat('excel')}
                  className={`justify-center gap-2 ${format === 'excel' ? 'bg-[#25343F] text-[#EAEFEF]' : 'bg-white text-[#25343F] hover:bg-[#EAEFEF]'}`}
                >
                  <FileSpreadsheet size={14} />
                  Excel
                </Button>
              </div>
            </div>
          </CardContent>
        </Card>

        <Card>
          <CardHeader className="pb-2">
            <CardTitle className="text-sm text-[#25343F]">Rapor Durumu</CardTitle>
            <CardDescription>Rapor hazirligini kontrol edip indirin.</CardDescription>
          </CardHeader>
          <CardContent className="space-y-4 pt-0">
            <div className="rounded-xl border border-[#BFC9D1]/80 bg-[#EAEFEF]/70 p-3">
              <p className="text-xs text-[#25343F]/85">Secilen Periyot</p>
              <p className="mt-1 text-sm font-semibold text-[#25343F]">{selectedLabel}</p>
              <p className="mt-1 text-xs text-[#25343F]/85">Format: {format.toUpperCase()}</p>
            </div>

            <div className="rounded-xl border border-[#BFC9D1]/80 bg-white p-3">
              <p className="text-xs font-semibold text-[#25343F]/90">Rapor Hazirlik Durumu</p>
              <div className="mt-2 flex items-center gap-2">
                {status === 'checking' && <LoaderCircle size={14} className="animate-spin text-[#25343F]" />}
                <span
                  className={`rounded-full px-2 py-1 text-[11px] font-semibold ${
                    status === 'ready'
                      ? 'bg-[#FF9B51]/25 text-[#25343F]'
                      : status === 'checking'
                        ? 'bg-[#BFC9D1]/50 text-[#25343F]'
                        : 'bg-[#EAEFEF] text-[#25343F]/85'
                  }`}
                >
                  {status === 'ready' ? 'Hazir' : status === 'checking' ? 'Kontrol ediliyor' : 'Hazir degil'}
                </span>
              </div>
            </div>

            <div className="grid grid-cols-1 gap-2 sm:grid-cols-2">
              <Button onClick={checkReportReady} className="bg-[#25343F] text-[#EAEFEF] hover:bg-[#1f2d37]">
                Hazir mi Kontrol Et
              </Button>
              <Button
                onClick={handleDownload}
                disabled={status !== 'ready'}
                className="gap-2 bg-[#FF9B51] text-[#25343F] hover:bg-[#f3a468] disabled:bg-[#BFC9D1] disabled:text-[#25343F]/90"
              >
                <Download size={14} />
                Indir
              </Button>
            </div>
          </CardContent>
        </Card>
      </div>
    </section>
  );
};

export default ReportsSection;

