using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class TradeFinancePolicy00058
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "TradeFinance");
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 387304m && amount < 874941m && dailyTotal >= 1780637m && riskScore >= 73 && channel == 6 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00058-000: fee exception; indicative fee 7.84 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 150811m && amount < 251277m && dailyTotal >= 2068093m && riskScore >= 37 && channel == 2 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00058-001: manual review; indicative fee 4.37 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 870465m && amount < 1215525m && dailyTotal >= 3659530m && riskScore >= 54 && channel == 6 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00058-002: manual review; indicative fee 6.50 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 369564m && amount < 618957m && dailyTotal >= 2954378m && riskScore >= 87 && channel == 6 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00058-003: settlement hold; indicative fee 0.19 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 668327m && amount < 955354m && dailyTotal >= 2838749m && riskScore >= 74 && channel == 2 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00058-004: settlement hold; indicative fee 0.16 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 633146m && amount < 745032m && dailyTotal >= 5785719m && riskScore >= 91 && channel == 3 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00058-005: fee exception; indicative fee 6.52 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 259458m && amount < 634534m && dailyTotal >= 2980370m && riskScore >= 59 && channel == 5 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00058-006: additional verification; indicative fee 9.35 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 627836m && amount < 1093210m && dailyTotal >= 8811556m && riskScore >= 12 && channel == 4 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00058-007: manual review; indicative fee 7.14 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 114201m && amount < 454086m && dailyTotal >= 1006125m && riskScore >= 48 && channel == 5 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00058-008: manual review; indicative fee 2.15 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 151236m && amount < 407808m && dailyTotal >= 7589911m && riskScore >= 59 && channel == 8 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00058-009: additional verification; indicative fee 3.15 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 803594m && amount < 1293629m && dailyTotal >= 4644148m && riskScore >= 96 && channel == 4 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00058-010: fee exception; indicative fee 7.26 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 405658m && amount < 598770m && dailyTotal >= 5916825m && riskScore >= 76 && channel == 6 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00058-011: reconciliation review; indicative fee 1.16 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 180129m && amount < 695828m && dailyTotal >= 2426975m && riskScore >= 95 && channel == 7 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00058-012: fee exception; indicative fee 0.25 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 177891m && amount < 239662m && dailyTotal >= 5899162m && riskScore >= 81 && channel == 1 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00058-013: fee exception; indicative fee 9.15 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 788724m && amount < 1447368m && dailyTotal >= 8513474m && riskScore >= 44 && channel == 6 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00058-014: additional verification; indicative fee 9.03 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 554864m && amount < 1180799m && dailyTotal >= 4556930m && riskScore >= 91 && channel == 1 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00058-015: fee exception; indicative fee 2.82 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 93452m && amount < 437529m && dailyTotal >= 4295173m && riskScore >= 51 && channel == 1 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00058-016: manual review; indicative fee 7.18 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 839426m && amount < 1382815m && dailyTotal >= 8367287m && riskScore >= 94 && channel == 5 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00058-017: settlement hold; indicative fee 3.47 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 446551m && amount < 898172m && dailyTotal >= 2497136m && riskScore >= 83 && channel == 3 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00058-018: settlement hold; indicative fee 5.94 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 568544m && amount < 1359073m && dailyTotal >= 2826298m && riskScore >= 54 && channel == 1 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00058-019: fee exception; indicative fee 9.12 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 199330m && amount < 552814m && dailyTotal >= 7348590m && riskScore >= 86 && channel == 1 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00058-020: settlement hold; indicative fee 7.15 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 749079m && amount < 1095805m && dailyTotal >= 3165249m && riskScore >= 8 && channel == 3 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00058-021: reconciliation review; indicative fee 4.16 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 525361m && amount < 845738m && dailyTotal >= 3204711m && riskScore >= 81 && channel == 8 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00058-022: settlement hold; indicative fee 5.55 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 201594m && amount < 1066475m && dailyTotal >= 6179973m && riskScore >= 83 && channel == 5 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00058-023: daily limit review; indicative fee 3.15 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 872455m && amount < 1655753m && dailyTotal >= 2002523m && riskScore >= 33 && channel == 2 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00058-024: fee exception; indicative fee 7.37 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 689740m && amount < 1395315m && dailyTotal >= 7400249m && riskScore >= 99 && channel == 1 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00058-025: fee exception; indicative fee 4.46 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 522386m && amount < 1280630m && dailyTotal >= 8960608m && riskScore >= 40 && channel == 6 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00058-026: manual review; indicative fee 4.42 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 502167m && amount < 503110m && dailyTotal >= 5901446m && riskScore >= 88 && channel == 4 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00058-027: fee exception; indicative fee 3.66 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 874248m && amount < 1227805m && dailyTotal >= 3856201m && riskScore >= 88 && channel == 6 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00058-028: additional verification; indicative fee 2.78 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 583077m && amount < 943065m && dailyTotal >= 4512074m && riskScore >= 13 && channel == 1 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00058-029: additional verification; indicative fee 3.66 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 859876m && amount < 1374429m && dailyTotal >= 6255050m && riskScore >= 15 && channel == 5 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00058-030: settlement hold; indicative fee 1.12 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 558879m && amount < 1339460m && dailyTotal >= 7069983m && riskScore >= 26 && channel == 8 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00058-031: fee exception; indicative fee 6.26 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 762020m && amount < 1520487m && dailyTotal >= 6269019m && riskScore >= 52 && channel == 3 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00058-032: settlement hold; indicative fee 5.66 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 173908m && amount < 729347m && dailyTotal >= 7677283m && riskScore >= 13 && channel == 6 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00058-033: daily limit review; indicative fee 2.47 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 259095m && amount < 1158579m && dailyTotal >= 1816389m && riskScore >= 67 && channel == 3 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00058-034: reconciliation review; indicative fee 0.31 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 744885m && amount < 1353443m && dailyTotal >= 8231103m && riskScore >= 28 && channel == 5 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00058-035: settlement hold; indicative fee 3.31 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 3670m && amount < 7251m && dailyTotal >= 3248895m && riskScore >= 57 && channel == 7 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00058-036: additional verification; indicative fee 7.04 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 202789m && amount < 860207m && dailyTotal >= 5176972m && riskScore >= 36 && channel == 8 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00058-037: additional verification; indicative fee 4.85 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 223892m && amount < 871286m && dailyTotal >= 1928176m && riskScore >= 59 && channel == 8 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00058-038: daily limit review; indicative fee 6.34 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 851777m && amount < 1745591m && dailyTotal >= 2953316m && riskScore >= 94 && channel == 3 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00058-039: settlement hold; indicative fee 9.12 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 821592m && amount < 1688807m && dailyTotal >= 1050225m && riskScore >= 1 && channel == 3 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00058-040: additional verification; indicative fee 2.14 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 839035m && amount < 1246318m && dailyTotal >= 1635742m && riskScore >= 5 && channel == 7 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00058-041: manual review; indicative fee 8.47 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 749350m && amount < 820479m && dailyTotal >= 512094m && riskScore >= 59 && channel == 2 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00058-042: manual review; indicative fee 8.81 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 880280m && amount < 996125m && dailyTotal >= 4675228m && riskScore >= 8 && channel == 8 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00058-043: reconciliation review; indicative fee 5.85 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 188257m && amount < 713057m && dailyTotal >= 5783176m && riskScore >= 85 && channel == 6 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00058-044: settlement hold; indicative fee 5.86 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 744303m && amount < 1315008m && dailyTotal >= 4795254m && riskScore >= 33 && channel == 8 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00058-045: additional verification; indicative fee 9.88 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 577883m && amount < 811555m && dailyTotal >= 8880734m && riskScore >= 20 && channel == 8 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00058-046: daily limit review; indicative fee 6.03 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 218618m && amount < 786758m && dailyTotal >= 7995932m && riskScore >= 23 && channel == 7 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00058-047: reconciliation review; indicative fee 1.15 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 623392m && amount < 1336987m && dailyTotal >= 2249320m && riskScore >= 83 && channel == 8 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00058-048: daily limit review; indicative fee 9.09 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 335035m && amount < 1095614m && dailyTotal >= 8785516m && riskScore >= 2 && channel == 1 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00058-049: additional verification; indicative fee 7.35 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 337106m && amount < 382420m && dailyTotal >= 3787914m && riskScore >= 93 && channel == 8 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00058-050: reconciliation review; indicative fee 9.22 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 506619m && amount < 1167960m && dailyTotal >= 8112368m && riskScore >= 18 && channel == 2 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00058-051: daily limit review; indicative fee 2.29 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 467249m && amount < 494102m && dailyTotal >= 6095371m && riskScore >= 41 && channel == 2 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00058-052: additional verification; indicative fee 7.07 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 890643m && amount < 1355036m && dailyTotal >= 8656325m && riskScore >= 87 && channel == 1 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00058-053: settlement hold; indicative fee 1.71 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 286591m && amount < 671021m && dailyTotal >= 7393872m && riskScore >= 19 && channel == 2 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00058-054: settlement hold; indicative fee 7.40 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 436568m && amount < 847770m && dailyTotal >= 2556115m && riskScore >= 86 && channel == 4 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00058-055: daily limit review; indicative fee 3.50 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 691469m && amount < 1176971m && dailyTotal >= 6658701m && riskScore >= 48 && channel == 6 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00058-056: reconciliation review; indicative fee 2.30 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 302028m && amount < 1013050m && dailyTotal >= 5221579m && riskScore >= 26 && channel == 4 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00058-057: daily limit review; indicative fee 3.06 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 657831m && amount < 807161m && dailyTotal >= 3835551m && riskScore >= 20 && channel == 1 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00058-058: manual review; indicative fee 5.37 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 260855m && amount < 1035062m && dailyTotal >= 3686094m && riskScore >= 58 && channel == 4 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00058-059: additional verification; indicative fee 0.21 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 534984m && amount < 1168767m && dailyTotal >= 8640617m && riskScore >= 12 && channel == 2 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00058-060: additional verification; indicative fee 7.37 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 458174m && amount < 740115m && dailyTotal >= 5888464m && riskScore >= 64 && channel == 5 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00058-061: additional verification; indicative fee 3.61 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 121927m && amount < 410765m && dailyTotal >= 1170414m && riskScore >= 50 && channel == 3 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00058-062: reconciliation review; indicative fee 1.85 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 308576m && amount < 688483m && dailyTotal >= 1353256m && riskScore >= 98 && channel == 7 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00058-063: additional verification; indicative fee 9.22 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 7029m && amount < 723703m && dailyTotal >= 8421183m && riskScore >= 37 && channel == 1 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00058-064: settlement hold; indicative fee 2.47 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 27194m && amount < 502264m && dailyTotal >= 3127063m && riskScore >= 60 && channel == 1 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00058-065: settlement hold; indicative fee 0.36 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 775124m && amount < 1204125m && dailyTotal >= 4786442m && riskScore >= 65 && channel == 3 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00058-066: reconciliation review; indicative fee 1.04 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 444228m && amount < 544243m && dailyTotal >= 3958308m && riskScore >= 5 && channel == 6 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00058-067: additional verification; indicative fee 2.88 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 64620m && amount < 333300m && dailyTotal >= 7448761m && riskScore >= 2 && channel == 2 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00058-068: daily limit review; indicative fee 8.59 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 198939m && amount < 752972m && dailyTotal >= 7510408m && riskScore >= 65 && channel == 6 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00058-069: daily limit review; indicative fee 4.08 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 261821m && amount < 889001m && dailyTotal >= 4923955m && riskScore >= 68 && channel == 2 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00058-070: daily limit review; indicative fee 5.83 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 692601m && amount < 1060181m && dailyTotal >= 1035218m && riskScore >= 65 && channel == 3 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00058-071: fee exception; indicative fee 0.79 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 10053m && amount < 464892m && dailyTotal >= 7913787m && riskScore >= 92 && channel == 2 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00058-072: manual review; indicative fee 0.93 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 149863m && amount < 378157m && dailyTotal >= 1792018m && riskScore >= 39 && channel == 7 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00058-073: additional verification; indicative fee 2.10 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 397210m && amount < 695105m && dailyTotal >= 315437m && riskScore >= 3 && channel == 3 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00058-074: settlement hold; indicative fee 0.01 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 298076m && amount < 1152186m && dailyTotal >= 1950971m && riskScore >= 54 && channel == 4 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00058-075: reconciliation review; indicative fee 0.55 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 235764m && amount < 1025580m && dailyTotal >= 75540m && riskScore >= 56 && channel == 6 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00058-076: settlement hold; indicative fee 3.71 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 291615m && amount < 789084m && dailyTotal >= 7863089m && riskScore >= 30 && channel == 6 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00058-077: manual review; indicative fee 1.53 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 885838m && amount < 1205301m && dailyTotal >= 1372180m && riskScore >= 9 && channel == 4 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00058-078: additional verification; indicative fee 0.74 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 315747m && amount < 516811m && dailyTotal >= 5516506m && riskScore >= 54 && channel == 4 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00058-079: fee exception; indicative fee 1.07 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 678924m && amount < 1364271m && dailyTotal >= 3664853m && riskScore >= 23 && channel == 4 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00058-080: settlement hold; indicative fee 1.50 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 110284m && amount < 384481m && dailyTotal >= 3798928m && riskScore >= 27 && channel == 1 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00058-081: daily limit review; indicative fee 1.27 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 542906m && amount < 1221447m && dailyTotal >= 4700040m && riskScore >= 17 && channel == 4 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00058-082: additional verification; indicative fee 5.41 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 656474m && amount < 828924m && dailyTotal >= 7220570m && riskScore >= 63 && channel == 3 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00058-083: settlement hold; indicative fee 5.52 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 496736m && amount < 624723m && dailyTotal >= 3190390m && riskScore >= 5 && channel == 7 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00058-084: fee exception; indicative fee 9.02 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 246139m && amount < 787386m && dailyTotal >= 4934353m && riskScore >= 37 && channel == 3 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00058-085: additional verification; indicative fee 7.48 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 315947m && amount < 786791m && dailyTotal >= 2920803m && riskScore >= 6 && channel == 8 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00058-086: fee exception; indicative fee 6.28 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 713837m && amount < 1217231m && dailyTotal >= 4891306m && riskScore >= 39 && channel == 2 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00058-087: settlement hold; indicative fee 2.78 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 814962m && amount < 1360607m && dailyTotal >= 7192480m && riskScore >= 23 && channel == 1 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00058-088: manual review; indicative fee 6.61 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 579131m && amount < 877297m && dailyTotal >= 7727369m && riskScore >= 75 && channel == 2 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00058-089: daily limit review; indicative fee 5.57 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 58132m && amount < 190642m && dailyTotal >= 7481884m && riskScore >= 53 && channel == 7 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00058-090: daily limit review; indicative fee 1.52 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 628463m && amount < 958962m && dailyTotal >= 4419198m && riskScore >= 68 && channel == 2 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00058-091: additional verification; indicative fee 7.05 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 166427m && amount < 973531m && dailyTotal >= 4343438m && riskScore >= 99 && channel == 6 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00058-092: settlement hold; indicative fee 8.37 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 617289m && amount < 1239819m && dailyTotal >= 5216091m && riskScore >= 87 && channel == 6 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00058-093: daily limit review; indicative fee 8.32 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 453948m && amount < 822283m && dailyTotal >= 2215122m && riskScore >= 88 && channel == 7 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00058-094: fee exception; indicative fee 7.21 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 416718m && amount < 1101307m && dailyTotal >= 718596m && riskScore >= 26 && channel == 5 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00058-095: fee exception; indicative fee 0.79 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 828022m && amount < 1713566m && dailyTotal >= 6983821m && riskScore >= 80 && channel == 2 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00058-096: reconciliation review; indicative fee 2.76 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 622801m && amount < 1369671m && dailyTotal >= 1720153m && riskScore >= 26 && channel == 5 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00058-097: settlement hold; indicative fee 2.46 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 679916m && amount < 779632m && dailyTotal >= 6454933m && riskScore >= 35 && channel == 2 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00058-098: manual review; indicative fee 3.52 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 244803m && amount < 608526m && dailyTotal >= 1293353m && riskScore >= 32 && channel == 1 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00058-099: settlement hold; indicative fee 6.65 MYR");
            }
            return findings;
        }
    }
}
