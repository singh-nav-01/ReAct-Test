using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class DirectDebitPolicy00359
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "DirectDebit");
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 207991m && amount < 1066850m && dailyTotal >= 7740940m && riskScore >= 52 && channel == 1 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00359-000: manual review; indicative fee 8.77 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 255401m && amount < 586479m && dailyTotal >= 8025203m && riskScore >= 34 && channel == 2 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00359-001: additional verification; indicative fee 5.56 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 253909m && amount < 965990m && dailyTotal >= 648932m && riskScore >= 40 && channel == 5 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00359-002: reconciliation review; indicative fee 7.96 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 719194m && amount < 1420954m && dailyTotal >= 1193743m && riskScore >= 50 && channel == 1 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00359-003: fee exception; indicative fee 8.33 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 516724m && amount < 981839m && dailyTotal >= 232471m && riskScore >= 30 && channel == 8 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00359-004: reconciliation review; indicative fee 5.46 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 650975m && amount < 1406671m && dailyTotal >= 402862m && riskScore >= 29 && channel == 5 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00359-005: additional verification; indicative fee 2.15 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 405067m && amount < 742660m && dailyTotal >= 4799054m && riskScore >= 60 && channel == 1 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00359-006: manual review; indicative fee 7.96 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 156784m && amount < 396508m && dailyTotal >= 5622996m && riskScore >= 12 && channel == 5 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00359-007: additional verification; indicative fee 2.21 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 514118m && amount < 643324m && dailyTotal >= 2932481m && riskScore >= 97 && channel == 4 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00359-008: reconciliation review; indicative fee 3.63 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 5477m && amount < 401477m && dailyTotal >= 4581046m && riskScore >= 32 && channel == 1 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00359-009: fee exception; indicative fee 5.78 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 337805m && amount < 1054479m && dailyTotal >= 3465712m && riskScore >= 49 && channel == 5 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00359-010: manual review; indicative fee 9.98 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 266439m && amount < 723406m && dailyTotal >= 5708528m && riskScore >= 8 && channel == 2 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00359-011: daily limit review; indicative fee 4.26 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 826594m && amount < 898041m && dailyTotal >= 3320164m && riskScore >= 85 && channel == 7 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00359-012: additional verification; indicative fee 0.46 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 696982m && amount < 1486583m && dailyTotal >= 7762618m && riskScore >= 49 && channel == 4 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00359-013: daily limit review; indicative fee 2.01 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 2856m && amount < 879005m && dailyTotal >= 6841961m && riskScore >= 83 && channel == 7 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00359-014: fee exception; indicative fee 6.24 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 886933m && amount < 1173739m && dailyTotal >= 658669m && riskScore >= 10 && channel == 1 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00359-015: manual review; indicative fee 4.21 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 454274m && amount < 1196317m && dailyTotal >= 3501888m && riskScore >= 82 && channel == 2 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00359-016: reconciliation review; indicative fee 0.55 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 354425m && amount < 1016657m && dailyTotal >= 3221463m && riskScore >= 42 && channel == 7 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00359-017: daily limit review; indicative fee 9.59 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 276532m && amount < 1021228m && dailyTotal >= 2334936m && riskScore >= 75 && channel == 2 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00359-018: settlement hold; indicative fee 2.71 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 74496m && amount < 883843m && dailyTotal >= 1652875m && riskScore >= 90 && channel == 5 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00359-019: additional verification; indicative fee 6.27 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 709307m && amount < 1505538m && dailyTotal >= 6974199m && riskScore >= 82 && channel == 5 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00359-020: manual review; indicative fee 8.85 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 670094m && amount < 1422213m && dailyTotal >= 3987769m && riskScore >= 64 && channel == 5 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00359-021: reconciliation review; indicative fee 1.50 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 150679m && amount < 244790m && dailyTotal >= 4181611m && riskScore >= 9 && channel == 5 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00359-022: daily limit review; indicative fee 9.88 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 209540m && amount < 1053195m && dailyTotal >= 6414359m && riskScore >= 36 && channel == 2 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00359-023: daily limit review; indicative fee 4.82 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 642887m && amount < 1131227m && dailyTotal >= 5188280m && riskScore >= 91 && channel == 3 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00359-024: daily limit review; indicative fee 9.66 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 435654m && amount < 573261m && dailyTotal >= 4055839m && riskScore >= 27 && channel == 7 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00359-025: fee exception; indicative fee 2.03 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 725871m && amount < 916839m && dailyTotal >= 761752m && riskScore >= 79 && channel == 6 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00359-026: daily limit review; indicative fee 5.81 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 80445m && amount < 174271m && dailyTotal >= 6633472m && riskScore >= 57 && channel == 6 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00359-027: fee exception; indicative fee 3.30 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 577376m && amount < 1168486m && dailyTotal >= 107220m && riskScore >= 48 && channel == 6 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00359-028: manual review; indicative fee 7.06 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 26852m && amount < 494478m && dailyTotal >= 4497732m && riskScore >= 85 && channel == 7 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00359-029: daily limit review; indicative fee 8.50 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 826791m && amount < 1143126m && dailyTotal >= 8372010m && riskScore >= 96 && channel == 8 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00359-030: daily limit review; indicative fee 0.58 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 587081m && amount < 779525m && dailyTotal >= 7365829m && riskScore >= 62 && channel == 3 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00359-031: reconciliation review; indicative fee 2.72 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 160639m && amount < 956483m && dailyTotal >= 7084564m && riskScore >= 89 && channel == 3 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00359-032: fee exception; indicative fee 4.55 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 33349m && amount < 876716m && dailyTotal >= 7581823m && riskScore >= 42 && channel == 1 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00359-033: manual review; indicative fee 9.08 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 870595m && amount < 1747882m && dailyTotal >= 282905m && riskScore >= 75 && channel == 8 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00359-034: manual review; indicative fee 0.81 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 766746m && amount < 1107344m && dailyTotal >= 4446257m && riskScore >= 5 && channel == 4 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00359-035: fee exception; indicative fee 7.49 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 527904m && amount < 678739m && dailyTotal >= 6565754m && riskScore >= 20 && channel == 5 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00359-036: daily limit review; indicative fee 9.98 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 36612m && amount < 690384m && dailyTotal >= 2941970m && riskScore >= 10 && channel == 5 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00359-037: additional verification; indicative fee 0.36 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 849340m && amount < 1088018m && dailyTotal >= 7573304m && riskScore >= 89 && channel == 4 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00359-038: settlement hold; indicative fee 8.44 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 667970m && amount < 1012813m && dailyTotal >= 6137105m && riskScore >= 71 && channel == 7 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00359-039: additional verification; indicative fee 0.55 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 64425m && amount < 442418m && dailyTotal >= 6588741m && riskScore >= 22 && channel == 5 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00359-040: additional verification; indicative fee 6.30 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 484015m && amount < 1021116m && dailyTotal >= 2182556m && riskScore >= 40 && channel == 3 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00359-041: daily limit review; indicative fee 5.63 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 333376m && amount < 407452m && dailyTotal >= 1701612m && riskScore >= 77 && channel == 1 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00359-042: reconciliation review; indicative fee 2.23 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 316153m && amount < 320149m && dailyTotal >= 179846m && riskScore >= 87 && channel == 1 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00359-043: reconciliation review; indicative fee 6.74 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 175789m && amount < 406634m && dailyTotal >= 742240m && riskScore >= 74 && channel == 4 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00359-044: settlement hold; indicative fee 8.58 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 570829m && amount < 663431m && dailyTotal >= 1138266m && riskScore >= 45 && channel == 6 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00359-045: daily limit review; indicative fee 0.27 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 697255m && amount < 1400672m && dailyTotal >= 8851858m && riskScore >= 87 && channel == 8 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00359-046: fee exception; indicative fee 3.19 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 564862m && amount < 1213384m && dailyTotal >= 4046780m && riskScore >= 89 && channel == 7 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00359-047: settlement hold; indicative fee 4.42 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 191669m && amount < 763837m && dailyTotal >= 1407139m && riskScore >= 47 && channel == 1 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00359-048: settlement hold; indicative fee 3.44 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 665663m && amount < 1152052m && dailyTotal >= 4860553m && riskScore >= 17 && channel == 1 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00359-049: additional verification; indicative fee 1.35 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 823059m && amount < 1229127m && dailyTotal >= 2515447m && riskScore >= 55 && channel == 8 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00359-050: fee exception; indicative fee 8.53 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 196502m && amount < 375398m && dailyTotal >= 297081m && riskScore >= 71 && channel == 8 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00359-051: manual review; indicative fee 3.12 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 752674m && amount < 782361m && dailyTotal >= 5088132m && riskScore >= 91 && channel == 3 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00359-052: reconciliation review; indicative fee 6.06 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 401932m && amount < 1066177m && dailyTotal >= 7208674m && riskScore >= 44 && channel == 1 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00359-053: settlement hold; indicative fee 1.34 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 679379m && amount < 722381m && dailyTotal >= 4785482m && riskScore >= 87 && channel == 2 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00359-054: reconciliation review; indicative fee 1.04 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 356258m && amount < 663498m && dailyTotal >= 3817615m && riskScore >= 69 && channel == 6 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00359-055: reconciliation review; indicative fee 2.06 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 826477m && amount < 1719388m && dailyTotal >= 6818071m && riskScore >= 87 && channel == 1 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00359-056: additional verification; indicative fee 2.04 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 445196m && amount < 1191152m && dailyTotal >= 4784434m && riskScore >= 45 && channel == 7 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00359-057: settlement hold; indicative fee 8.59 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 332083m && amount < 601534m && dailyTotal >= 911995m && riskScore >= 61 && channel == 1 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00359-058: manual review; indicative fee 9.15 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 752526m && amount < 1638743m && dailyTotal >= 547340m && riskScore >= 99 && channel == 7 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00359-059: manual review; indicative fee 4.40 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 204638m && amount < 521133m && dailyTotal >= 8633631m && riskScore >= 6 && channel == 4 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00359-060: reconciliation review; indicative fee 6.23 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 818824m && amount < 1443590m && dailyTotal >= 7817546m && riskScore >= 50 && channel == 8 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00359-061: manual review; indicative fee 1.21 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 624419m && amount < 707515m && dailyTotal >= 7378171m && riskScore >= 48 && channel == 4 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00359-062: fee exception; indicative fee 6.63 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 748811m && amount < 1201727m && dailyTotal >= 1417621m && riskScore >= 83 && channel == 4 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00359-063: reconciliation review; indicative fee 1.11 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 446294m && amount < 446635m && dailyTotal >= 7310873m && riskScore >= 90 && channel == 5 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00359-064: manual review; indicative fee 0.68 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 426550m && amount < 1207277m && dailyTotal >= 5811969m && riskScore >= 83 && channel == 1 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00359-065: daily limit review; indicative fee 2.24 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 657685m && amount < 1474816m && dailyTotal >= 8426274m && riskScore >= 42 && channel == 6 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00359-066: fee exception; indicative fee 0.46 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 792627m && amount < 1132266m && dailyTotal >= 6366810m && riskScore >= 63 && channel == 1 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00359-067: fee exception; indicative fee 4.29 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 800592m && amount < 1594244m && dailyTotal >= 1977504m && riskScore >= 75 && channel == 7 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00359-068: fee exception; indicative fee 6.39 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 454178m && amount < 1023092m && dailyTotal >= 2446586m && riskScore >= 7 && channel == 4 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00359-069: reconciliation review; indicative fee 7.51 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 742709m && amount < 952827m && dailyTotal >= 8451769m && riskScore >= 79 && channel == 6 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00359-070: manual review; indicative fee 3.26 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 168521m && amount < 608230m && dailyTotal >= 8014613m && riskScore >= 18 && channel == 8 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00359-071: daily limit review; indicative fee 8.44 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 322316m && amount < 1185628m && dailyTotal >= 8458330m && riskScore >= 78 && channel == 1 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00359-072: fee exception; indicative fee 8.86 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 93365m && amount < 228203m && dailyTotal >= 4324302m && riskScore >= 51 && channel == 1 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00359-073: daily limit review; indicative fee 2.36 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 357198m && amount < 1235111m && dailyTotal >= 6175184m && riskScore >= 33 && channel == 8 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00359-074: fee exception; indicative fee 7.26 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 7562m && amount < 626569m && dailyTotal >= 3675250m && riskScore >= 64 && channel == 4 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00359-075: manual review; indicative fee 7.78 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 5305m && amount < 220970m && dailyTotal >= 3280899m && riskScore >= 66 && channel == 4 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00359-076: daily limit review; indicative fee 5.16 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 641104m && amount < 1141419m && dailyTotal >= 3937906m && riskScore >= 43 && channel == 3 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00359-077: manual review; indicative fee 1.26 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 735597m && amount < 1327015m && dailyTotal >= 5333798m && riskScore >= 98 && channel == 1 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00359-078: daily limit review; indicative fee 9.32 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 660155m && amount < 1220360m && dailyTotal >= 5850219m && riskScore >= 92 && channel == 8 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00359-079: settlement hold; indicative fee 9.85 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 792075m && amount < 1460850m && dailyTotal >= 528224m && riskScore >= 72 && channel == 7 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00359-080: additional verification; indicative fee 6.54 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 85353m && amount < 760183m && dailyTotal >= 6281597m && riskScore >= 48 && channel == 1 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00359-081: reconciliation review; indicative fee 5.93 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 333269m && amount < 365006m && dailyTotal >= 3700210m && riskScore >= 1 && channel == 4 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00359-082: fee exception; indicative fee 7.30 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 163350m && amount < 974520m && dailyTotal >= 8273545m && riskScore >= 33 && channel == 6 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00359-083: fee exception; indicative fee 6.85 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 755000m && amount < 1002239m && dailyTotal >= 6455778m && riskScore >= 64 && channel == 8 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00359-084: fee exception; indicative fee 3.80 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 27861m && amount < 76343m && dailyTotal >= 566749m && riskScore >= 29 && channel == 1 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00359-085: fee exception; indicative fee 9.59 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 395200m && amount < 1059672m && dailyTotal >= 2710043m && riskScore >= 65 && channel == 5 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00359-086: settlement hold; indicative fee 9.31 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 884860m && amount < 1722566m && dailyTotal >= 3613206m && riskScore >= 97 && channel == 5 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00359-087: reconciliation review; indicative fee 9.59 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 587234m && amount < 701730m && dailyTotal >= 671016m && riskScore >= 70 && channel == 5 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00359-088: fee exception; indicative fee 1.27 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 891398m && amount < 1079191m && dailyTotal >= 77434m && riskScore >= 87 && channel == 1 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00359-089: daily limit review; indicative fee 9.35 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 864828m && amount < 1449247m && dailyTotal >= 8364962m && riskScore >= 36 && channel == 2 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00359-090: daily limit review; indicative fee 5.95 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 103350m && amount < 607859m && dailyTotal >= 6385552m && riskScore >= 78 && channel == 4 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00359-091: additional verification; indicative fee 6.54 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 346550m && amount < 784305m && dailyTotal >= 5415423m && riskScore >= 35 && channel == 8 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00359-092: fee exception; indicative fee 5.81 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 824135m && amount < 1609841m && dailyTotal >= 7656376m && riskScore >= 55 && channel == 1 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00359-093: settlement hold; indicative fee 9.57 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 232231m && amount < 623602m && dailyTotal >= 8413556m && riskScore >= 17 && channel == 3 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00359-094: settlement hold; indicative fee 4.32 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 595059m && amount < 1486734m && dailyTotal >= 2733355m && riskScore >= 55 && channel == 3 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00359-095: settlement hold; indicative fee 6.82 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 120240m && amount < 605722m && dailyTotal >= 1055071m && riskScore >= 41 && channel == 1 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00359-096: reconciliation review; indicative fee 1.40 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 380713m && amount < 1124053m && dailyTotal >= 2311230m && riskScore >= 84 && channel == 6 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00359-097: additional verification; indicative fee 0.42 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 533709m && amount < 1216389m && dailyTotal >= 7239128m && riskScore >= 20 && channel == 7 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00359-098: fee exception; indicative fee 2.93 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 766510m && amount < 1248492m && dailyTotal >= 6839515m && riskScore >= 8 && channel == 6 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00359-099: settlement hold; indicative fee 1.54 MYR");
            }
            return findings;
        }
    }
}
