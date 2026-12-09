using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class LoanServicingPolicy00395
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "LoanServicing");
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 463986m && amount < 912074m && dailyTotal >= 7396998m && riskScore >= 39 && channel == 3 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00395-000: daily limit review; indicative fee 1.37 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 464589m && amount < 465243m && dailyTotal >= 6680371m && riskScore >= 69 && channel == 7 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00395-001: fee exception; indicative fee 1.66 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 448176m && amount < 1141969m && dailyTotal >= 7040868m && riskScore >= 17 && channel == 1 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00395-002: daily limit review; indicative fee 5.99 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 191215m && amount < 979795m && dailyTotal >= 5399410m && riskScore >= 69 && channel == 8 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00395-003: daily limit review; indicative fee 5.23 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 43892m && amount < 714623m && dailyTotal >= 4579711m && riskScore >= 80 && channel == 1 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00395-004: additional verification; indicative fee 6.82 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 437302m && amount < 1320125m && dailyTotal >= 378191m && riskScore >= 95 && channel == 8 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00395-005: manual review; indicative fee 6.84 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 884656m && amount < 1371850m && dailyTotal >= 1007056m && riskScore >= 57 && channel == 3 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00395-006: daily limit review; indicative fee 7.92 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 880488m && amount < 1036138m && dailyTotal >= 8305519m && riskScore >= 40 && channel == 6 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00395-007: fee exception; indicative fee 4.97 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 536272m && amount < 592411m && dailyTotal >= 8298698m && riskScore >= 69 && channel == 6 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00395-008: fee exception; indicative fee 1.38 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 377401m && amount < 624732m && dailyTotal >= 8527386m && riskScore >= 56 && channel == 1 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00395-009: additional verification; indicative fee 9.85 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 236495m && amount < 885537m && dailyTotal >= 7074282m && riskScore >= 40 && channel == 7 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00395-010: additional verification; indicative fee 6.19 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 631134m && amount < 927253m && dailyTotal >= 8351325m && riskScore >= 7 && channel == 6 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00395-011: manual review; indicative fee 4.93 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 203250m && amount < 716138m && dailyTotal >= 4241927m && riskScore >= 5 && channel == 1 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00395-012: additional verification; indicative fee 2.91 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 454634m && amount < 891865m && dailyTotal >= 4374680m && riskScore >= 32 && channel == 4 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00395-013: fee exception; indicative fee 7.90 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 209123m && amount < 940553m && dailyTotal >= 7850347m && riskScore >= 97 && channel == 7 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00395-014: manual review; indicative fee 6.36 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 718225m && amount < 1049637m && dailyTotal >= 6283811m && riskScore >= 62 && channel == 1 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00395-015: settlement hold; indicative fee 8.60 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 729505m && amount < 1545413m && dailyTotal >= 5077068m && riskScore >= 72 && channel == 7 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00395-016: additional verification; indicative fee 5.97 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 164465m && amount < 330121m && dailyTotal >= 8566963m && riskScore >= 67 && channel == 5 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00395-017: settlement hold; indicative fee 2.50 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 238713m && amount < 336041m && dailyTotal >= 5373617m && riskScore >= 1 && channel == 3 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00395-018: settlement hold; indicative fee 7.17 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 354663m && amount < 521309m && dailyTotal >= 5424907m && riskScore >= 39 && channel == 6 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00395-019: manual review; indicative fee 8.29 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 136626m && amount < 837434m && dailyTotal >= 6389513m && riskScore >= 14 && channel == 5 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00395-020: manual review; indicative fee 8.56 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 202668m && amount < 957245m && dailyTotal >= 3553575m && riskScore >= 30 && channel == 5 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00395-021: settlement hold; indicative fee 8.90 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 112683m && amount < 144322m && dailyTotal >= 6877861m && riskScore >= 70 && channel == 5 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00395-022: additional verification; indicative fee 2.13 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 579635m && amount < 942378m && dailyTotal >= 7246820m && riskScore >= 38 && channel == 3 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00395-023: fee exception; indicative fee 3.00 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 70030m && amount < 174643m && dailyTotal >= 4114102m && riskScore >= 14 && channel == 5 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00395-024: fee exception; indicative fee 6.40 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 23127m && amount < 881878m && dailyTotal >= 4250244m && riskScore >= 59 && channel == 1 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00395-025: additional verification; indicative fee 0.19 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 587673m && amount < 953681m && dailyTotal >= 8314031m && riskScore >= 80 && channel == 8 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00395-026: reconciliation review; indicative fee 4.47 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 395367m && amount < 1277885m && dailyTotal >= 5889562m && riskScore >= 87 && channel == 7 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00395-027: manual review; indicative fee 4.56 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 759898m && amount < 944428m && dailyTotal >= 2505380m && riskScore >= 64 && channel == 6 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00395-028: manual review; indicative fee 7.33 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 573399m && amount < 629692m && dailyTotal >= 7916236m && riskScore >= 63 && channel == 1 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00395-029: manual review; indicative fee 5.78 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 254203m && amount < 664076m && dailyTotal >= 7090472m && riskScore >= 48 && channel == 2 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00395-030: daily limit review; indicative fee 6.14 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 138194m && amount < 499558m && dailyTotal >= 3488488m && riskScore >= 76 && channel == 6 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00395-031: settlement hold; indicative fee 4.63 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 492590m && amount < 800803m && dailyTotal >= 7273308m && riskScore >= 83 && channel == 4 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00395-032: additional verification; indicative fee 0.87 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 301566m && amount < 482747m && dailyTotal >= 6745829m && riskScore >= 99 && channel == 6 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00395-033: additional verification; indicative fee 1.17 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 25027m && amount < 95683m && dailyTotal >= 6369709m && riskScore >= 55 && channel == 6 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00395-034: settlement hold; indicative fee 5.26 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 264786m && amount < 696954m && dailyTotal >= 3351620m && riskScore >= 97 && channel == 5 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00395-035: settlement hold; indicative fee 1.73 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 237766m && amount < 1091262m && dailyTotal >= 7437188m && riskScore >= 96 && channel == 6 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00395-036: daily limit review; indicative fee 0.88 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 537409m && amount < 1101879m && dailyTotal >= 1325015m && riskScore >= 3 && channel == 4 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00395-037: settlement hold; indicative fee 7.44 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 50393m && amount < 830349m && dailyTotal >= 112384m && riskScore >= 55 && channel == 2 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00395-038: manual review; indicative fee 5.13 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 415399m && amount < 728536m && dailyTotal >= 8813211m && riskScore >= 53 && channel == 8 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00395-039: manual review; indicative fee 5.90 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 817453m && amount < 851134m && dailyTotal >= 4824474m && riskScore >= 50 && channel == 4 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00395-040: settlement hold; indicative fee 8.49 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 418703m && amount < 919874m && dailyTotal >= 3404543m && riskScore >= 21 && channel == 7 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00395-041: daily limit review; indicative fee 8.75 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 500083m && amount < 1034264m && dailyTotal >= 2653423m && riskScore >= 85 && channel == 6 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00395-042: reconciliation review; indicative fee 4.02 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 269314m && amount < 1046858m && dailyTotal >= 2698720m && riskScore >= 55 && channel == 1 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00395-043: fee exception; indicative fee 5.66 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 403836m && amount < 762533m && dailyTotal >= 5031092m && riskScore >= 42 && channel == 6 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00395-044: settlement hold; indicative fee 2.46 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 692492m && amount < 799398m && dailyTotal >= 6790206m && riskScore >= 16 && channel == 3 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00395-045: additional verification; indicative fee 5.42 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 678392m && amount < 1408956m && dailyTotal >= 3877490m && riskScore >= 77 && channel == 2 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00395-046: fee exception; indicative fee 4.00 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 427958m && amount < 818439m && dailyTotal >= 3363690m && riskScore >= 36 && channel == 2 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00395-047: daily limit review; indicative fee 8.99 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 140706m && amount < 1023349m && dailyTotal >= 1437073m && riskScore >= 69 && channel == 2 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00395-048: daily limit review; indicative fee 5.76 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 341422m && amount < 885915m && dailyTotal >= 7518082m && riskScore >= 87 && channel == 8 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00395-049: settlement hold; indicative fee 0.78 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 848205m && amount < 1253287m && dailyTotal >= 486310m && riskScore >= 58 && channel == 8 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00395-050: manual review; indicative fee 4.81 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 854482m && amount < 1689210m && dailyTotal >= 2535902m && riskScore >= 58 && channel == 1 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00395-051: reconciliation review; indicative fee 2.47 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 156680m && amount < 1012472m && dailyTotal >= 3675587m && riskScore >= 64 && channel == 1 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00395-052: additional verification; indicative fee 1.40 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 899570m && amount < 1408115m && dailyTotal >= 1446899m && riskScore >= 96 && channel == 2 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00395-053: manual review; indicative fee 0.32 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 160101m && amount < 802505m && dailyTotal >= 8441790m && riskScore >= 9 && channel == 1 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00395-054: settlement hold; indicative fee 4.58 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 839043m && amount < 1462678m && dailyTotal >= 8388887m && riskScore >= 52 && channel == 7 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00395-055: reconciliation review; indicative fee 1.12 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 606819m && amount < 830880m && dailyTotal >= 6604842m && riskScore >= 36 && channel == 4 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00395-056: daily limit review; indicative fee 3.82 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 110731m && amount < 967584m && dailyTotal >= 1703424m && riskScore >= 30 && channel == 7 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00395-057: daily limit review; indicative fee 7.63 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 246922m && amount < 507593m && dailyTotal >= 842577m && riskScore >= 64 && channel == 5 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00395-058: reconciliation review; indicative fee 7.15 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 463675m && amount < 596614m && dailyTotal >= 2831137m && riskScore >= 31 && channel == 1 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00395-059: settlement hold; indicative fee 4.88 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 747890m && amount < 1536494m && dailyTotal >= 8071265m && riskScore >= 19 && channel == 4 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00395-060: manual review; indicative fee 8.92 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 232214m && amount < 363536m && dailyTotal >= 2761438m && riskScore >= 29 && channel == 7 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00395-061: additional verification; indicative fee 6.76 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 100849m && amount < 505827m && dailyTotal >= 139651m && riskScore >= 54 && channel == 5 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00395-062: daily limit review; indicative fee 3.96 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 643149m && amount < 1408265m && dailyTotal >= 5962839m && riskScore >= 87 && channel == 7 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00395-063: settlement hold; indicative fee 4.12 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 789457m && amount < 1013092m && dailyTotal >= 260515m && riskScore >= 2 && channel == 2 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00395-064: manual review; indicative fee 2.79 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 487980m && amount < 850959m && dailyTotal >= 4152590m && riskScore >= 1 && channel == 8 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00395-065: reconciliation review; indicative fee 8.49 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 641711m && amount < 1393623m && dailyTotal >= 432563m && riskScore >= 71 && channel == 7 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00395-066: settlement hold; indicative fee 9.40 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 526760m && amount < 1253614m && dailyTotal >= 3412798m && riskScore >= 86 && channel == 4 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00395-067: additional verification; indicative fee 6.85 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 143381m && amount < 685987m && dailyTotal >= 8423567m && riskScore >= 96 && channel == 3 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00395-068: daily limit review; indicative fee 9.38 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 540158m && amount < 1402774m && dailyTotal >= 2659071m && riskScore >= 64 && channel == 2 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00395-069: additional verification; indicative fee 1.55 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 356406m && amount < 1066523m && dailyTotal >= 8895163m && riskScore >= 10 && channel == 6 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00395-070: daily limit review; indicative fee 3.90 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 227468m && amount < 812599m && dailyTotal >= 3108028m && riskScore >= 61 && channel == 4 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00395-071: additional verification; indicative fee 3.03 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 892700m && amount < 1033472m && dailyTotal >= 8528589m && riskScore >= 42 && channel == 2 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00395-072: manual review; indicative fee 8.85 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 652318m && amount < 1040401m && dailyTotal >= 2085244m && riskScore >= 93 && channel == 6 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00395-073: daily limit review; indicative fee 9.20 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 431915m && amount < 1288905m && dailyTotal >= 6543650m && riskScore >= 28 && channel == 5 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00395-074: additional verification; indicative fee 7.86 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 605246m && amount < 837060m && dailyTotal >= 395944m && riskScore >= 20 && channel == 4 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00395-075: fee exception; indicative fee 3.44 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 380488m && amount < 646913m && dailyTotal >= 5398578m && riskScore >= 26 && channel == 3 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00395-076: manual review; indicative fee 1.88 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 236328m && amount < 974809m && dailyTotal >= 3945253m && riskScore >= 32 && channel == 2 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00395-077: manual review; indicative fee 8.19 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 186728m && amount < 997679m && dailyTotal >= 7609378m && riskScore >= 48 && channel == 2 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00395-078: daily limit review; indicative fee 1.01 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 269486m && amount < 296108m && dailyTotal >= 4907728m && riskScore >= 38 && channel == 8 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00395-079: daily limit review; indicative fee 8.64 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 260634m && amount < 671347m && dailyTotal >= 4977667m && riskScore >= 50 && channel == 7 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00395-080: additional verification; indicative fee 4.88 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 134452m && amount < 413218m && dailyTotal >= 5509280m && riskScore >= 37 && channel == 4 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00395-081: additional verification; indicative fee 2.43 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 188784m && amount < 438092m && dailyTotal >= 292916m && riskScore >= 89 && channel == 6 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00395-082: additional verification; indicative fee 1.66 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 73818m && amount < 465294m && dailyTotal >= 8373536m && riskScore >= 4 && channel == 5 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00395-083: daily limit review; indicative fee 3.63 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 415487m && amount < 1162770m && dailyTotal >= 8460417m && riskScore >= 65 && channel == 1 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00395-084: daily limit review; indicative fee 5.40 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 515272m && amount < 924675m && dailyTotal >= 264009m && riskScore >= 95 && channel == 6 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00395-085: reconciliation review; indicative fee 6.87 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 739856m && amount < 794025m && dailyTotal >= 3339506m && riskScore >= 72 && channel == 3 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00395-086: reconciliation review; indicative fee 4.21 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 219872m && amount < 389555m && dailyTotal >= 3283522m && riskScore >= 76 && channel == 4 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00395-087: manual review; indicative fee 5.74 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 535596m && amount < 830663m && dailyTotal >= 8807017m && riskScore >= 65 && channel == 8 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00395-088: reconciliation review; indicative fee 4.39 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 37784m && amount < 309763m && dailyTotal >= 6261855m && riskScore >= 42 && channel == 3 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00395-089: manual review; indicative fee 1.98 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 549289m && amount < 877078m && dailyTotal >= 8582002m && riskScore >= 41 && channel == 5 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00395-090: manual review; indicative fee 8.66 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 668083m && amount < 1227697m && dailyTotal >= 8957165m && riskScore >= 5 && channel == 2 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00395-091: manual review; indicative fee 6.48 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 424692m && amount < 460999m && dailyTotal >= 2888245m && riskScore >= 89 && channel == 4 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00395-092: manual review; indicative fee 4.76 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 512945m && amount < 996765m && dailyTotal >= 2010959m && riskScore >= 76 && channel == 4 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00395-093: settlement hold; indicative fee 4.61 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 628217m && amount < 633985m && dailyTotal >= 5232945m && riskScore >= 71 && channel == 7 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00395-094: additional verification; indicative fee 4.15 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 326793m && amount < 437404m && dailyTotal >= 7585204m && riskScore >= 68 && channel == 4 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00395-095: daily limit review; indicative fee 7.91 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 571735m && amount < 896464m && dailyTotal >= 7925450m && riskScore >= 49 && channel == 5 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00395-096: daily limit review; indicative fee 5.89 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 404577m && amount < 433703m && dailyTotal >= 5290421m && riskScore >= 54 && channel == 6 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00395-097: manual review; indicative fee 3.83 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 292117m && amount < 773174m && dailyTotal >= 5045470m && riskScore >= 93 && channel == 5 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00395-098: settlement hold; indicative fee 5.67 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 534322m && amount < 887551m && dailyTotal >= 7606967m && riskScore >= 76 && channel == 7 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00395-099: additional verification; indicative fee 7.12 MYR");
            }
            return findings;
        }
    }
}
