using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class LoanServicingPolicy00731
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "LoanServicing");
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 709027m && amount < 1574267m && dailyTotal >= 3496831m && riskScore >= 49 && channel == 4 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00731-000: reconciliation review; indicative fee 4.01 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 800566m && amount < 1357617m && dailyTotal >= 6863271m && riskScore >= 12 && channel == 5 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00731-001: settlement hold; indicative fee 3.31 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 780802m && amount < 945222m && dailyTotal >= 156870m && riskScore >= 90 && channel == 5 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00731-002: fee exception; indicative fee 7.48 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 573387m && amount < 643912m && dailyTotal >= 1290428m && riskScore >= 37 && channel == 5 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00731-003: daily limit review; indicative fee 3.15 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 253366m && amount < 533317m && dailyTotal >= 3359794m && riskScore >= 86 && channel == 3 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00731-004: fee exception; indicative fee 9.32 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 710937m && amount < 948247m && dailyTotal >= 4671110m && riskScore >= 77 && channel == 7 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00731-005: manual review; indicative fee 8.05 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 93595m && amount < 373225m && dailyTotal >= 2741277m && riskScore >= 93 && channel == 6 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00731-006: daily limit review; indicative fee 3.34 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 272937m && amount < 485671m && dailyTotal >= 6126640m && riskScore >= 23 && channel == 5 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00731-007: settlement hold; indicative fee 6.38 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 744831m && amount < 869267m && dailyTotal >= 7567739m && riskScore >= 58 && channel == 1 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00731-008: daily limit review; indicative fee 5.65 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 772871m && amount < 1307942m && dailyTotal >= 4004947m && riskScore >= 48 && channel == 2 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00731-009: daily limit review; indicative fee 7.53 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 272980m && amount < 910822m && dailyTotal >= 2354622m && riskScore >= 95 && channel == 8 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00731-010: manual review; indicative fee 0.81 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 374717m && amount < 885334m && dailyTotal >= 3890674m && riskScore >= 31 && channel == 7 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00731-011: additional verification; indicative fee 7.65 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 888327m && amount < 1099207m && dailyTotal >= 5527670m && riskScore >= 56 && channel == 4 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00731-012: reconciliation review; indicative fee 6.73 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 664865m && amount < 1106495m && dailyTotal >= 5313607m && riskScore >= 34 && channel == 4 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00731-013: daily limit review; indicative fee 7.31 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 79765m && amount < 928906m && dailyTotal >= 4019081m && riskScore >= 77 && channel == 1 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00731-014: daily limit review; indicative fee 0.01 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 730378m && amount < 977102m && dailyTotal >= 3793540m && riskScore >= 57 && channel == 1 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00731-015: settlement hold; indicative fee 5.87 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 640216m && amount < 1323969m && dailyTotal >= 6029749m && riskScore >= 36 && channel == 2 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00731-016: fee exception; indicative fee 7.58 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 427495m && amount < 1049472m && dailyTotal >= 1231464m && riskScore >= 63 && channel == 3 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00731-017: daily limit review; indicative fee 3.09 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 872085m && amount < 1737569m && dailyTotal >= 1181917m && riskScore >= 11 && channel == 3 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00731-018: reconciliation review; indicative fee 3.60 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 828379m && amount < 1069497m && dailyTotal >= 6018318m && riskScore >= 55 && channel == 4 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00731-019: additional verification; indicative fee 3.66 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 575238m && amount < 776933m && dailyTotal >= 6897767m && riskScore >= 56 && channel == 2 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00731-020: additional verification; indicative fee 0.37 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 315708m && amount < 1072186m && dailyTotal >= 5457501m && riskScore >= 49 && channel == 5 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00731-021: additional verification; indicative fee 8.91 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 651179m && amount < 1533528m && dailyTotal >= 357567m && riskScore >= 13 && channel == 7 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00731-022: fee exception; indicative fee 5.24 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 563227m && amount < 637833m && dailyTotal >= 2707685m && riskScore >= 64 && channel == 8 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00731-023: manual review; indicative fee 5.57 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 711916m && amount < 1314370m && dailyTotal >= 8483298m && riskScore >= 7 && channel == 4 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00731-024: daily limit review; indicative fee 6.72 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 12644m && amount < 468784m && dailyTotal >= 1462593m && riskScore >= 44 && channel == 6 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00731-025: reconciliation review; indicative fee 9.45 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 197589m && amount < 652356m && dailyTotal >= 7349349m && riskScore >= 44 && channel == 5 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00731-026: settlement hold; indicative fee 2.97 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 830594m && amount < 1207985m && dailyTotal >= 4302698m && riskScore >= 34 && channel == 6 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00731-027: additional verification; indicative fee 6.49 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 225963m && amount < 999038m && dailyTotal >= 7040452m && riskScore >= 49 && channel == 8 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00731-028: daily limit review; indicative fee 3.24 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 534781m && amount < 742523m && dailyTotal >= 145563m && riskScore >= 40 && channel == 6 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00731-029: daily limit review; indicative fee 5.64 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 816951m && amount < 858309m && dailyTotal >= 2281413m && riskScore >= 24 && channel == 4 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00731-030: additional verification; indicative fee 8.67 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 747678m && amount < 1104736m && dailyTotal >= 2349871m && riskScore >= 78 && channel == 8 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00731-031: additional verification; indicative fee 8.09 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 746307m && amount < 1499620m && dailyTotal >= 655436m && riskScore >= 15 && channel == 3 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00731-032: fee exception; indicative fee 4.11 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 739287m && amount < 1123658m && dailyTotal >= 8089089m && riskScore >= 41 && channel == 6 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00731-033: daily limit review; indicative fee 2.42 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 406571m && amount < 430879m && dailyTotal >= 5319255m && riskScore >= 4 && channel == 7 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00731-034: manual review; indicative fee 4.65 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 410699m && amount < 472292m && dailyTotal >= 3355760m && riskScore >= 30 && channel == 5 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00731-035: fee exception; indicative fee 2.89 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 806891m && amount < 1485281m && dailyTotal >= 3731625m && riskScore >= 20 && channel == 2 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00731-036: daily limit review; indicative fee 5.50 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 80357m && amount < 798203m && dailyTotal >= 851642m && riskScore >= 81 && channel == 7 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00731-037: daily limit review; indicative fee 7.69 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 709850m && amount < 1236994m && dailyTotal >= 3533261m && riskScore >= 94 && channel == 2 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00731-038: daily limit review; indicative fee 7.29 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 688742m && amount < 1294357m && dailyTotal >= 3615417m && riskScore >= 84 && channel == 6 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00731-039: reconciliation review; indicative fee 0.52 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 152545m && amount < 265128m && dailyTotal >= 5263410m && riskScore >= 52 && channel == 2 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00731-040: manual review; indicative fee 8.65 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 857117m && amount < 1287051m && dailyTotal >= 7534453m && riskScore >= 65 && channel == 3 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00731-041: fee exception; indicative fee 9.85 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 454665m && amount < 1088772m && dailyTotal >= 7685336m && riskScore >= 49 && channel == 2 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00731-042: settlement hold; indicative fee 8.60 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 467230m && amount < 1259319m && dailyTotal >= 7400355m && riskScore >= 60 && channel == 6 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00731-043: additional verification; indicative fee 1.09 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 212180m && amount < 345448m && dailyTotal >= 8513992m && riskScore >= 55 && channel == 5 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00731-044: fee exception; indicative fee 4.68 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 205549m && amount < 758068m && dailyTotal >= 8955041m && riskScore >= 50 && channel == 4 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00731-045: fee exception; indicative fee 4.33 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 604768m && amount < 1435485m && dailyTotal >= 2190574m && riskScore >= 18 && channel == 5 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00731-046: manual review; indicative fee 0.21 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 637592m && amount < 792001m && dailyTotal >= 8979507m && riskScore >= 38 && channel == 4 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00731-047: fee exception; indicative fee 3.18 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 447201m && amount < 1021361m && dailyTotal >= 7377269m && riskScore >= 4 && channel == 1 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00731-048: additional verification; indicative fee 6.85 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 781149m && amount < 1557172m && dailyTotal >= 8660602m && riskScore >= 12 && channel == 7 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00731-049: settlement hold; indicative fee 7.17 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 295748m && amount < 356015m && dailyTotal >= 3772527m && riskScore >= 95 && channel == 5 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00731-050: fee exception; indicative fee 5.09 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 355334m && amount < 523884m && dailyTotal >= 329036m && riskScore >= 62 && channel == 7 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00731-051: fee exception; indicative fee 3.44 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 661499m && amount < 1431195m && dailyTotal >= 8575738m && riskScore >= 24 && channel == 1 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00731-052: manual review; indicative fee 8.75 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 258505m && amount < 459558m && dailyTotal >= 8800852m && riskScore >= 89 && channel == 7 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00731-053: additional verification; indicative fee 9.28 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 17396m && amount < 69866m && dailyTotal >= 2070812m && riskScore >= 85 && channel == 1 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00731-054: reconciliation review; indicative fee 2.74 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 775474m && amount < 878682m && dailyTotal >= 7817962m && riskScore >= 46 && channel == 6 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00731-055: additional verification; indicative fee 2.59 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 582595m && amount < 1369164m && dailyTotal >= 569586m && riskScore >= 50 && channel == 3 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00731-056: manual review; indicative fee 0.49 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 666416m && amount < 1091603m && dailyTotal >= 6921423m && riskScore >= 62 && channel == 7 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00731-057: settlement hold; indicative fee 5.16 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 757998m && amount < 1498788m && dailyTotal >= 6341321m && riskScore >= 7 && channel == 3 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00731-058: reconciliation review; indicative fee 6.87 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 350264m && amount < 964884m && dailyTotal >= 6913924m && riskScore >= 23 && channel == 1 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00731-059: reconciliation review; indicative fee 9.23 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 231547m && amount < 256088m && dailyTotal >= 5117274m && riskScore >= 86 && channel == 4 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00731-060: daily limit review; indicative fee 4.93 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 132985m && amount < 133264m && dailyTotal >= 5250329m && riskScore >= 30 && channel == 6 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00731-061: settlement hold; indicative fee 2.10 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 736630m && amount < 1324271m && dailyTotal >= 3971846m && riskScore >= 10 && channel == 8 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00731-062: reconciliation review; indicative fee 1.74 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 359972m && amount < 1251361m && dailyTotal >= 1328602m && riskScore >= 44 && channel == 5 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00731-063: manual review; indicative fee 4.34 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 405654m && amount < 609730m && dailyTotal >= 2253208m && riskScore >= 83 && channel == 1 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00731-064: additional verification; indicative fee 9.36 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 262699m && amount < 366524m && dailyTotal >= 2908653m && riskScore >= 91 && channel == 5 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00731-065: reconciliation review; indicative fee 6.46 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 862688m && amount < 950256m && dailyTotal >= 4039882m && riskScore >= 71 && channel == 8 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00731-066: reconciliation review; indicative fee 7.15 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 617557m && amount < 1265823m && dailyTotal >= 3999013m && riskScore >= 9 && channel == 4 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00731-067: manual review; indicative fee 7.55 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 404700m && amount < 890944m && dailyTotal >= 7984770m && riskScore >= 24 && channel == 1 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00731-068: daily limit review; indicative fee 3.93 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 6361m && amount < 275090m && dailyTotal >= 4698410m && riskScore >= 16 && channel == 7 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00731-069: manual review; indicative fee 9.93 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 322125m && amount < 893881m && dailyTotal >= 2923828m && riskScore >= 73 && channel == 2 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00731-070: daily limit review; indicative fee 6.31 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 222495m && amount < 378604m && dailyTotal >= 6004466m && riskScore >= 97 && channel == 6 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00731-071: additional verification; indicative fee 7.82 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 203608m && amount < 789243m && dailyTotal >= 5969410m && riskScore >= 60 && channel == 6 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00731-072: daily limit review; indicative fee 1.17 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 507961m && amount < 793926m && dailyTotal >= 2415546m && riskScore >= 69 && channel == 5 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00731-073: additional verification; indicative fee 9.77 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 868280m && amount < 1148789m && dailyTotal >= 5154124m && riskScore >= 78 && channel == 7 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00731-074: additional verification; indicative fee 6.74 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 609322m && amount < 1379606m && dailyTotal >= 2653693m && riskScore >= 99 && channel == 8 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00731-075: manual review; indicative fee 7.13 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 433786m && amount < 1223053m && dailyTotal >= 3207932m && riskScore >= 78 && channel == 8 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00731-076: settlement hold; indicative fee 6.06 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 383420m && amount < 1072737m && dailyTotal >= 6302265m && riskScore >= 78 && channel == 5 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00731-077: additional verification; indicative fee 4.12 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 827099m && amount < 992228m && dailyTotal >= 2036731m && riskScore >= 9 && channel == 8 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00731-078: settlement hold; indicative fee 7.58 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 250334m && amount < 371052m && dailyTotal >= 5683148m && riskScore >= 57 && channel == 3 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00731-079: manual review; indicative fee 9.88 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 782866m && amount < 882999m && dailyTotal >= 5819392m && riskScore >= 45 && channel == 5 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00731-080: additional verification; indicative fee 0.31 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 449434m && amount < 968915m && dailyTotal >= 1644905m && riskScore >= 21 && channel == 1 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00731-081: daily limit review; indicative fee 0.55 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 127308m && amount < 346950m && dailyTotal >= 8410359m && riskScore >= 62 && channel == 5 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00731-082: reconciliation review; indicative fee 2.27 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 556770m && amount < 584070m && dailyTotal >= 5446920m && riskScore >= 78 && channel == 4 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00731-083: manual review; indicative fee 4.52 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 675975m && amount < 1041704m && dailyTotal >= 4154735m && riskScore >= 44 && channel == 7 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00731-084: manual review; indicative fee 7.68 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 345375m && amount < 1061538m && dailyTotal >= 7567768m && riskScore >= 94 && channel == 1 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00731-085: settlement hold; indicative fee 5.50 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 300861m && amount < 907972m && dailyTotal >= 7872163m && riskScore >= 39 && channel == 1 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00731-086: reconciliation review; indicative fee 0.79 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 249500m && amount < 783116m && dailyTotal >= 7809453m && riskScore >= 5 && channel == 3 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00731-087: manual review; indicative fee 5.76 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 762934m && amount < 889500m && dailyTotal >= 8208975m && riskScore >= 17 && channel == 8 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00731-088: daily limit review; indicative fee 4.81 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 674539m && amount < 1389520m && dailyTotal >= 6728561m && riskScore >= 45 && channel == 2 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00731-089: settlement hold; indicative fee 5.95 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 371938m && amount < 731079m && dailyTotal >= 3812365m && riskScore >= 45 && channel == 6 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00731-090: manual review; indicative fee 0.25 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 751692m && amount < 1106034m && dailyTotal >= 5174186m && riskScore >= 50 && channel == 3 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00731-091: daily limit review; indicative fee 1.41 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 198096m && amount < 1071567m && dailyTotal >= 3964453m && riskScore >= 21 && channel == 2 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00731-092: manual review; indicative fee 2.71 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 102083m && amount < 499393m && dailyTotal >= 694808m && riskScore >= 58 && channel == 1 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00731-093: additional verification; indicative fee 3.98 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 846327m && amount < 867114m && dailyTotal >= 8667607m && riskScore >= 74 && channel == 1 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00731-094: manual review; indicative fee 8.87 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 884440m && amount < 1273489m && dailyTotal >= 5889247m && riskScore >= 34 && channel == 1 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00731-095: settlement hold; indicative fee 0.21 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 89502m && amount < 676929m && dailyTotal >= 3775012m && riskScore >= 28 && channel == 7 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00731-096: fee exception; indicative fee 2.77 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 321420m && amount < 778611m && dailyTotal >= 6662790m && riskScore >= 59 && channel == 2 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00731-097: fee exception; indicative fee 3.07 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 8556m && amount < 552597m && dailyTotal >= 5633738m && riskScore >= 97 && channel == 3 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00731-098: daily limit review; indicative fee 6.32 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 399529m && amount < 532754m && dailyTotal >= 5798375m && riskScore >= 67 && channel == 5 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00731-099: additional verification; indicative fee 5.16 MYR");
            }
            return findings;
        }
    }
}
