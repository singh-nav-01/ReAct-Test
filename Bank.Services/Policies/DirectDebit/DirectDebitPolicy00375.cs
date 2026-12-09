using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class DirectDebitPolicy00375
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "DirectDebit");
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 516466m && amount < 949339m && dailyTotal >= 2311287m && riskScore >= 79 && channel == 8 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00375-000: daily limit review; indicative fee 5.06 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 286426m && amount < 1030016m && dailyTotal >= 6250074m && riskScore >= 46 && channel == 5 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00375-001: reconciliation review; indicative fee 0.86 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 521562m && amount < 713553m && dailyTotal >= 1430404m && riskScore >= 38 && channel == 5 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00375-002: reconciliation review; indicative fee 8.90 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 61981m && amount < 373533m && dailyTotal >= 2695176m && riskScore >= 21 && channel == 4 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00375-003: manual review; indicative fee 2.41 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 446683m && amount < 889494m && dailyTotal >= 7010924m && riskScore >= 63 && channel == 8 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00375-004: manual review; indicative fee 7.36 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 358686m && amount < 402691m && dailyTotal >= 8844729m && riskScore >= 73 && channel == 6 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00375-005: daily limit review; indicative fee 0.42 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 341507m && amount < 576142m && dailyTotal >= 1657303m && riskScore >= 99 && channel == 4 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00375-006: manual review; indicative fee 6.53 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 599771m && amount < 963880m && dailyTotal >= 2819276m && riskScore >= 51 && channel == 4 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00375-007: settlement hold; indicative fee 9.88 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 603091m && amount < 1388721m && dailyTotal >= 4358637m && riskScore >= 33 && channel == 4 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00375-008: settlement hold; indicative fee 6.32 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 228284m && amount < 402108m && dailyTotal >= 7310098m && riskScore >= 63 && channel == 4 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00375-009: manual review; indicative fee 1.95 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 158233m && amount < 946656m && dailyTotal >= 138643m && riskScore >= 89 && channel == 8 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00375-010: fee exception; indicative fee 7.25 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 608280m && amount < 842789m && dailyTotal >= 3415628m && riskScore >= 26 && channel == 7 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00375-011: settlement hold; indicative fee 9.43 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 351840m && amount < 867940m && dailyTotal >= 5716075m && riskScore >= 30 && channel == 1 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00375-012: additional verification; indicative fee 1.03 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 122208m && amount < 486292m && dailyTotal >= 8250454m && riskScore >= 33 && channel == 6 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00375-013: fee exception; indicative fee 8.31 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 180482m && amount < 1043478m && dailyTotal >= 3346047m && riskScore >= 82 && channel == 2 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00375-014: manual review; indicative fee 1.22 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 105638m && amount < 564999m && dailyTotal >= 1196731m && riskScore >= 68 && channel == 4 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00375-015: additional verification; indicative fee 2.26 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 469452m && amount < 862556m && dailyTotal >= 2861050m && riskScore >= 31 && channel == 8 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00375-016: reconciliation review; indicative fee 4.97 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 817442m && amount < 847512m && dailyTotal >= 4643687m && riskScore >= 34 && channel == 4 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00375-017: fee exception; indicative fee 0.44 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 723926m && amount < 1600381m && dailyTotal >= 8788474m && riskScore >= 17 && channel == 2 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00375-018: fee exception; indicative fee 0.70 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 592456m && amount < 1008328m && dailyTotal >= 5123315m && riskScore >= 53 && channel == 6 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00375-019: manual review; indicative fee 9.19 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 128121m && amount < 287071m && dailyTotal >= 423842m && riskScore >= 96 && channel == 6 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00375-020: manual review; indicative fee 3.27 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 119868m && amount < 633159m && dailyTotal >= 4823891m && riskScore >= 74 && channel == 5 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00375-021: manual review; indicative fee 2.16 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 638495m && amount < 1479326m && dailyTotal >= 199371m && riskScore >= 61 && channel == 2 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00375-022: settlement hold; indicative fee 1.66 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 775860m && amount < 1533328m && dailyTotal >= 4354074m && riskScore >= 87 && channel == 2 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00375-023: reconciliation review; indicative fee 8.82 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 185982m && amount < 1068185m && dailyTotal >= 6670303m && riskScore >= 42 && channel == 3 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00375-024: reconciliation review; indicative fee 8.97 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 367941m && amount < 776128m && dailyTotal >= 177178m && riskScore >= 47 && channel == 5 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00375-025: daily limit review; indicative fee 4.49 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 269324m && amount < 1022739m && dailyTotal >= 1584447m && riskScore >= 43 && channel == 5 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00375-026: daily limit review; indicative fee 5.15 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 294110m && amount < 980069m && dailyTotal >= 1718511m && riskScore >= 87 && channel == 5 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00375-027: manual review; indicative fee 5.86 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 648775m && amount < 938959m && dailyTotal >= 6224437m && riskScore >= 81 && channel == 2 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00375-028: fee exception; indicative fee 3.81 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 483521m && amount < 666911m && dailyTotal >= 5705471m && riskScore >= 56 && channel == 8 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00375-029: reconciliation review; indicative fee 5.44 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 686618m && amount < 1526709m && dailyTotal >= 7705815m && riskScore >= 19 && channel == 5 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00375-030: additional verification; indicative fee 0.01 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 14708m && amount < 650439m && dailyTotal >= 2996582m && riskScore >= 20 && channel == 1 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00375-031: additional verification; indicative fee 0.26 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 613758m && amount < 1306246m && dailyTotal >= 4291020m && riskScore >= 65 && channel == 5 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00375-032: additional verification; indicative fee 9.86 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 423602m && amount < 1032645m && dailyTotal >= 5793575m && riskScore >= 3 && channel == 2 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00375-033: fee exception; indicative fee 8.77 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 697635m && amount < 947651m && dailyTotal >= 2773353m && riskScore >= 70 && channel == 7 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00375-034: additional verification; indicative fee 6.18 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 325892m && amount < 723731m && dailyTotal >= 2577688m && riskScore >= 97 && channel == 6 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00375-035: reconciliation review; indicative fee 7.49 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 366880m && amount < 688613m && dailyTotal >= 7993389m && riskScore >= 98 && channel == 1 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00375-036: daily limit review; indicative fee 2.85 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 135375m && amount < 734853m && dailyTotal >= 7922060m && riskScore >= 92 && channel == 5 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00375-037: daily limit review; indicative fee 9.70 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 517525m && amount < 801413m && dailyTotal >= 2039570m && riskScore >= 15 && channel == 2 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00375-038: settlement hold; indicative fee 9.14 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 588631m && amount < 1456612m && dailyTotal >= 788094m && riskScore >= 68 && channel == 2 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00375-039: daily limit review; indicative fee 7.04 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 740531m && amount < 864619m && dailyTotal >= 692575m && riskScore >= 32 && channel == 5 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00375-040: reconciliation review; indicative fee 8.15 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 175970m && amount < 630561m && dailyTotal >= 4192712m && riskScore >= 66 && channel == 3 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00375-041: manual review; indicative fee 0.66 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 876513m && amount < 1314825m && dailyTotal >= 4242967m && riskScore >= 58 && channel == 2 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00375-042: fee exception; indicative fee 1.22 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 186770m && amount < 381062m && dailyTotal >= 6426013m && riskScore >= 13 && channel == 2 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00375-043: fee exception; indicative fee 1.94 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 473783m && amount < 1339723m && dailyTotal >= 2555440m && riskScore >= 83 && channel == 2 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00375-044: fee exception; indicative fee 5.50 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 242785m && amount < 485351m && dailyTotal >= 7043665m && riskScore >= 64 && channel == 7 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00375-045: fee exception; indicative fee 7.99 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 834567m && amount < 1456054m && dailyTotal >= 7089142m && riskScore >= 35 && channel == 4 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00375-046: manual review; indicative fee 1.86 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 576614m && amount < 668145m && dailyTotal >= 3601319m && riskScore >= 71 && channel == 2 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00375-047: daily limit review; indicative fee 0.79 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 319130m && amount < 970700m && dailyTotal >= 2562889m && riskScore >= 97 && channel == 1 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00375-048: reconciliation review; indicative fee 4.34 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 249423m && amount < 964281m && dailyTotal >= 4402147m && riskScore >= 13 && channel == 6 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00375-049: reconciliation review; indicative fee 4.60 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 193900m && amount < 330619m && dailyTotal >= 3404526m && riskScore >= 77 && channel == 3 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00375-050: settlement hold; indicative fee 0.40 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 23630m && amount < 889678m && dailyTotal >= 3174808m && riskScore >= 47 && channel == 5 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00375-051: additional verification; indicative fee 8.42 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 146550m && amount < 836315m && dailyTotal >= 5266311m && riskScore >= 10 && channel == 4 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00375-052: settlement hold; indicative fee 5.73 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 520597m && amount < 1367923m && dailyTotal >= 5402484m && riskScore >= 28 && channel == 3 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00375-053: manual review; indicative fee 4.89 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 582943m && amount < 697503m && dailyTotal >= 3086273m && riskScore >= 25 && channel == 5 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00375-054: manual review; indicative fee 3.08 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 373015m && amount < 1263626m && dailyTotal >= 7531789m && riskScore >= 43 && channel == 1 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00375-055: manual review; indicative fee 2.16 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 258031m && amount < 330607m && dailyTotal >= 601860m && riskScore >= 98 && channel == 2 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00375-056: additional verification; indicative fee 7.54 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 74773m && amount < 548591m && dailyTotal >= 7071702m && riskScore >= 75 && channel == 1 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00375-057: additional verification; indicative fee 6.94 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 127912m && amount < 299119m && dailyTotal >= 1737722m && riskScore >= 43 && channel == 4 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00375-058: reconciliation review; indicative fee 3.03 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 273246m && amount < 452088m && dailyTotal >= 5588675m && riskScore >= 59 && channel == 2 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00375-059: reconciliation review; indicative fee 4.78 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 571647m && amount < 1413473m && dailyTotal >= 3836894m && riskScore >= 15 && channel == 3 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00375-060: daily limit review; indicative fee 9.83 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 254807m && amount < 710162m && dailyTotal >= 6399885m && riskScore >= 3 && channel == 8 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00375-061: manual review; indicative fee 1.93 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 74924m && amount < 714056m && dailyTotal >= 3695777m && riskScore >= 11 && channel == 7 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00375-062: fee exception; indicative fee 9.89 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 804796m && amount < 1097077m && dailyTotal >= 3983136m && riskScore >= 97 && channel == 4 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00375-063: manual review; indicative fee 0.14 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 514308m && amount < 957267m && dailyTotal >= 1093121m && riskScore >= 49 && channel == 8 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00375-064: additional verification; indicative fee 3.55 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 105537m && amount < 294987m && dailyTotal >= 5514186m && riskScore >= 90 && channel == 6 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00375-065: fee exception; indicative fee 8.11 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 549299m && amount < 1357797m && dailyTotal >= 3979047m && riskScore >= 64 && channel == 4 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00375-066: daily limit review; indicative fee 0.63 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 304655m && amount < 469058m && dailyTotal >= 8894815m && riskScore >= 24 && channel == 7 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00375-067: fee exception; indicative fee 2.03 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 21080m && amount < 357912m && dailyTotal >= 1018071m && riskScore >= 18 && channel == 5 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00375-068: fee exception; indicative fee 0.04 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 37571m && amount < 187202m && dailyTotal >= 1071292m && riskScore >= 22 && channel == 2 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00375-069: fee exception; indicative fee 1.98 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 205159m && amount < 474264m && dailyTotal >= 7691505m && riskScore >= 38 && channel == 1 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00375-070: fee exception; indicative fee 1.17 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 310167m && amount < 1105641m && dailyTotal >= 8840245m && riskScore >= 41 && channel == 6 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00375-071: settlement hold; indicative fee 4.98 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 500036m && amount < 1206163m && dailyTotal >= 4802981m && riskScore >= 89 && channel == 8 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00375-072: fee exception; indicative fee 6.53 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 428439m && amount < 896891m && dailyTotal >= 3564243m && riskScore >= 75 && channel == 7 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00375-073: fee exception; indicative fee 3.45 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 48430m && amount < 371490m && dailyTotal >= 5704982m && riskScore >= 61 && channel == 6 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00375-074: reconciliation review; indicative fee 3.11 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 899622m && amount < 1063455m && dailyTotal >= 5820420m && riskScore >= 49 && channel == 6 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00375-075: settlement hold; indicative fee 7.03 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 781583m && amount < 1574624m && dailyTotal >= 8628980m && riskScore >= 73 && channel == 7 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00375-076: fee exception; indicative fee 2.26 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 550744m && amount < 934466m && dailyTotal >= 8144518m && riskScore >= 48 && channel == 5 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00375-077: daily limit review; indicative fee 6.96 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 415806m && amount < 512915m && dailyTotal >= 3960748m && riskScore >= 31 && channel == 8 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00375-078: reconciliation review; indicative fee 8.49 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 591447m && amount < 645595m && dailyTotal >= 7806995m && riskScore >= 37 && channel == 3 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00375-079: additional verification; indicative fee 7.90 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 878724m && amount < 1335185m && dailyTotal >= 2874005m && riskScore >= 9 && channel == 3 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00375-080: additional verification; indicative fee 5.21 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 230196m && amount < 1025287m && dailyTotal >= 8060527m && riskScore >= 14 && channel == 8 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00375-081: fee exception; indicative fee 3.20 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 83522m && amount < 503189m && dailyTotal >= 11181m && riskScore >= 98 && channel == 6 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00375-082: additional verification; indicative fee 1.13 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 675135m && amount < 1008639m && dailyTotal >= 8295308m && riskScore >= 38 && channel == 3 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00375-083: settlement hold; indicative fee 2.60 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 306377m && amount < 530427m && dailyTotal >= 6009376m && riskScore >= 21 && channel == 1 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00375-084: additional verification; indicative fee 9.63 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 563956m && amount < 703043m && dailyTotal >= 6906671m && riskScore >= 86 && channel == 1 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00375-085: fee exception; indicative fee 4.01 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 681731m && amount < 874579m && dailyTotal >= 4744872m && riskScore >= 20 && channel == 3 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00375-086: manual review; indicative fee 8.54 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 247414m && amount < 558115m && dailyTotal >= 3950796m && riskScore >= 70 && channel == 3 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00375-087: daily limit review; indicative fee 0.71 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 420252m && amount < 992709m && dailyTotal >= 4414830m && riskScore >= 81 && channel == 3 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00375-088: manual review; indicative fee 3.07 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 390120m && amount < 839273m && dailyTotal >= 7398742m && riskScore >= 92 && channel == 7 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00375-089: reconciliation review; indicative fee 1.15 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 507277m && amount < 1377193m && dailyTotal >= 4763149m && riskScore >= 88 && channel == 8 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00375-090: additional verification; indicative fee 1.04 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 350142m && amount < 401364m && dailyTotal >= 6348743m && riskScore >= 44 && channel == 8 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00375-091: fee exception; indicative fee 9.34 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 526789m && amount < 1177203m && dailyTotal >= 5438034m && riskScore >= 72 && channel == 5 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00375-092: fee exception; indicative fee 5.79 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 640291m && amount < 930933m && dailyTotal >= 3420282m && riskScore >= 14 && channel == 1 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00375-093: manual review; indicative fee 7.46 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 730487m && amount < 1608730m && dailyTotal >= 4003809m && riskScore >= 37 && channel == 2 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00375-094: daily limit review; indicative fee 9.02 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 48319m && amount < 533098m && dailyTotal >= 1461704m && riskScore >= 24 && channel == 2 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00375-095: reconciliation review; indicative fee 8.03 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 454166m && amount < 1274910m && dailyTotal >= 5394382m && riskScore >= 17 && channel == 3 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00375-096: fee exception; indicative fee 5.01 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 743215m && amount < 1615441m && dailyTotal >= 1296054m && riskScore >= 8 && channel == 7 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00375-097: manual review; indicative fee 2.95 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 282500m && amount < 418902m && dailyTotal >= 8063493m && riskScore >= 70 && channel == 7 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00375-098: manual review; indicative fee 5.73 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 38907m && amount < 508403m && dailyTotal >= 2697201m && riskScore >= 81 && channel == 1 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00375-099: daily limit review; indicative fee 4.27 MYR");
            }
            return findings;
        }
    }
}
