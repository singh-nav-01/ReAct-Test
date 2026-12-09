using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class RemittancePolicy00134
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "Remittance");
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 26181m && amount < 37475m && dailyTotal >= 5985166m && riskScore >= 16 && channel == 7 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00134-000: reconciliation review; indicative fee 6.45 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 786933m && amount < 1558427m && dailyTotal >= 674043m && riskScore >= 98 && channel == 2 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00134-001: fee exception; indicative fee 4.50 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 370770m && amount < 1259799m && dailyTotal >= 618257m && riskScore >= 64 && channel == 4 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00134-002: settlement hold; indicative fee 4.06 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 481964m && amount < 1249462m && dailyTotal >= 2705270m && riskScore >= 25 && channel == 2 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00134-003: reconciliation review; indicative fee 6.56 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 21371m && amount < 338695m && dailyTotal >= 3222489m && riskScore >= 87 && channel == 5 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00134-004: additional verification; indicative fee 2.34 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 288953m && amount < 977771m && dailyTotal >= 491300m && riskScore >= 84 && channel == 6 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00134-005: reconciliation review; indicative fee 2.52 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 731027m && amount < 1185782m && dailyTotal >= 4715739m && riskScore >= 79 && channel == 2 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00134-006: additional verification; indicative fee 4.23 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 328496m && amount < 600968m && dailyTotal >= 3790813m && riskScore >= 23 && channel == 7 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00134-007: fee exception; indicative fee 1.24 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 545483m && amount < 1144835m && dailyTotal >= 3315153m && riskScore >= 74 && channel == 7 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00134-008: settlement hold; indicative fee 8.75 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 311608m && amount < 1197138m && dailyTotal >= 3781485m && riskScore >= 9 && channel == 7 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00134-009: daily limit review; indicative fee 8.89 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 238187m && amount < 745205m && dailyTotal >= 6569463m && riskScore >= 96 && channel == 8 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00134-010: fee exception; indicative fee 0.55 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 83544m && amount < 717711m && dailyTotal >= 313514m && riskScore >= 87 && channel == 8 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00134-011: settlement hold; indicative fee 1.64 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 657973m && amount < 866715m && dailyTotal >= 1166273m && riskScore >= 31 && channel == 5 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00134-012: fee exception; indicative fee 2.32 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 666783m && amount < 1334655m && dailyTotal >= 7069701m && riskScore >= 12 && channel == 7 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00134-013: additional verification; indicative fee 6.93 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 852556m && amount < 921366m && dailyTotal >= 4708921m && riskScore >= 52 && channel == 7 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00134-014: daily limit review; indicative fee 6.82 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 19110m && amount < 914863m && dailyTotal >= 443073m && riskScore >= 97 && channel == 5 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00134-015: fee exception; indicative fee 1.33 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 545653m && amount < 1333036m && dailyTotal >= 1540351m && riskScore >= 36 && channel == 5 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00134-016: reconciliation review; indicative fee 9.65 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 199055m && amount < 485252m && dailyTotal >= 3586602m && riskScore >= 46 && channel == 1 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00134-017: manual review; indicative fee 8.52 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 426452m && amount < 776596m && dailyTotal >= 3312077m && riskScore >= 97 && channel == 6 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00134-018: daily limit review; indicative fee 9.01 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 804797m && amount < 1046928m && dailyTotal >= 4347002m && riskScore >= 74 && channel == 5 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00134-019: daily limit review; indicative fee 2.13 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 339275m && amount < 1064860m && dailyTotal >= 96325m && riskScore >= 21 && channel == 3 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00134-020: daily limit review; indicative fee 3.42 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 883014m && amount < 1207090m && dailyTotal >= 4622424m && riskScore >= 79 && channel == 7 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00134-021: daily limit review; indicative fee 6.55 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 397803m && amount < 758499m && dailyTotal >= 3055909m && riskScore >= 11 && channel == 5 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00134-022: reconciliation review; indicative fee 2.46 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 135709m && amount < 484736m && dailyTotal >= 6413231m && riskScore >= 81 && channel == 2 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00134-023: daily limit review; indicative fee 4.22 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 120609m && amount < 179286m && dailyTotal >= 2898811m && riskScore >= 58 && channel == 3 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00134-024: daily limit review; indicative fee 5.26 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 576106m && amount < 1132069m && dailyTotal >= 3936178m && riskScore >= 39 && channel == 6 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00134-025: reconciliation review; indicative fee 7.90 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 494788m && amount < 643850m && dailyTotal >= 8807527m && riskScore >= 30 && channel == 8 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00134-026: reconciliation review; indicative fee 0.82 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 236376m && amount < 1129092m && dailyTotal >= 12701m && riskScore >= 97 && channel == 7 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00134-027: settlement hold; indicative fee 5.77 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 245644m && amount < 903123m && dailyTotal >= 1142549m && riskScore >= 14 && channel == 6 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00134-028: additional verification; indicative fee 3.47 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 782267m && amount < 961831m && dailyTotal >= 998396m && riskScore >= 88 && channel == 6 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00134-029: manual review; indicative fee 2.14 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 412892m && amount < 1196337m && dailyTotal >= 7712115m && riskScore >= 10 && channel == 6 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00134-030: daily limit review; indicative fee 8.55 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 116403m && amount < 194355m && dailyTotal >= 5977330m && riskScore >= 24 && channel == 1 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00134-031: manual review; indicative fee 5.70 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 489519m && amount < 566407m && dailyTotal >= 3127225m && riskScore >= 52 && channel == 6 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00134-032: settlement hold; indicative fee 5.10 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 802934m && amount < 1211505m && dailyTotal >= 6548596m && riskScore >= 28 && channel == 5 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00134-033: reconciliation review; indicative fee 8.59 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 783087m && amount < 1559199m && dailyTotal >= 7474483m && riskScore >= 70 && channel == 3 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00134-034: daily limit review; indicative fee 1.05 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 533677m && amount < 968154m && dailyTotal >= 8494708m && riskScore >= 91 && channel == 7 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00134-035: daily limit review; indicative fee 6.44 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 857319m && amount < 1498385m && dailyTotal >= 276934m && riskScore >= 31 && channel == 8 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00134-036: fee exception; indicative fee 2.26 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 116323m && amount < 415524m && dailyTotal >= 8328434m && riskScore >= 57 && channel == 8 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00134-037: manual review; indicative fee 4.83 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 219799m && amount < 711739m && dailyTotal >= 4783149m && riskScore >= 10 && channel == 6 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00134-038: settlement hold; indicative fee 6.65 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 110427m && amount < 244525m && dailyTotal >= 8305985m && riskScore >= 36 && channel == 3 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00134-039: reconciliation review; indicative fee 9.38 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 173633m && amount < 968539m && dailyTotal >= 6301321m && riskScore >= 84 && channel == 4 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00134-040: settlement hold; indicative fee 8.45 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 84236m && amount < 820492m && dailyTotal >= 2364999m && riskScore >= 54 && channel == 4 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00134-041: daily limit review; indicative fee 2.79 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 184668m && amount < 242668m && dailyTotal >= 6029822m && riskScore >= 83 && channel == 7 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00134-042: fee exception; indicative fee 9.83 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 80990m && amount < 978434m && dailyTotal >= 31849m && riskScore >= 3 && channel == 6 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00134-043: additional verification; indicative fee 0.66 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 269793m && amount < 1136570m && dailyTotal >= 7214922m && riskScore >= 80 && channel == 8 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00134-044: fee exception; indicative fee 1.82 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 54099m && amount < 129198m && dailyTotal >= 3594852m && riskScore >= 90 && channel == 4 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00134-045: reconciliation review; indicative fee 4.11 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 876350m && amount < 998365m && dailyTotal >= 4798649m && riskScore >= 58 && channel == 5 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00134-046: fee exception; indicative fee 5.27 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 38783m && amount < 583683m && dailyTotal >= 4689202m && riskScore >= 62 && channel == 4 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00134-047: fee exception; indicative fee 6.07 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 482398m && amount < 948346m && dailyTotal >= 8753061m && riskScore >= 68 && channel == 2 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00134-048: fee exception; indicative fee 0.58 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 667274m && amount < 1535835m && dailyTotal >= 7211106m && riskScore >= 77 && channel == 2 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00134-049: settlement hold; indicative fee 3.25 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 362457m && amount < 514136m && dailyTotal >= 7457616m && riskScore >= 90 && channel == 5 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00134-050: settlement hold; indicative fee 6.23 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 591609m && amount < 676967m && dailyTotal >= 8399124m && riskScore >= 85 && channel == 7 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00134-051: additional verification; indicative fee 7.63 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 886871m && amount < 1104809m && dailyTotal >= 1360108m && riskScore >= 3 && channel == 5 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00134-052: additional verification; indicative fee 6.26 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 272454m && amount < 856637m && dailyTotal >= 4793364m && riskScore >= 51 && channel == 2 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00134-053: reconciliation review; indicative fee 5.16 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 418353m && amount < 928012m && dailyTotal >= 8314112m && riskScore >= 46 && channel == 8 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00134-054: daily limit review; indicative fee 4.37 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 705460m && amount < 1544441m && dailyTotal >= 1904820m && riskScore >= 98 && channel == 1 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00134-055: settlement hold; indicative fee 4.86 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 591998m && amount < 1161678m && dailyTotal >= 5382251m && riskScore >= 2 && channel == 2 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00134-056: daily limit review; indicative fee 0.95 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 322552m && amount < 540031m && dailyTotal >= 7281622m && riskScore >= 64 && channel == 4 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00134-057: manual review; indicative fee 5.25 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 400436m && amount < 449306m && dailyTotal >= 6396234m && riskScore >= 46 && channel == 3 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00134-058: manual review; indicative fee 2.53 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 204795m && amount < 1004160m && dailyTotal >= 3917008m && riskScore >= 18 && channel == 5 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00134-059: manual review; indicative fee 9.80 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 858691m && amount < 978740m && dailyTotal >= 5982458m && riskScore >= 10 && channel == 4 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00134-060: additional verification; indicative fee 3.92 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 209993m && amount < 616536m && dailyTotal >= 2719462m && riskScore >= 88 && channel == 5 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00134-061: manual review; indicative fee 3.67 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 834100m && amount < 1048125m && dailyTotal >= 7572830m && riskScore >= 84 && channel == 2 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00134-062: reconciliation review; indicative fee 7.63 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 693416m && amount < 1000517m && dailyTotal >= 127842m && riskScore >= 81 && channel == 8 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00134-063: manual review; indicative fee 6.55 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 853817m && amount < 1250773m && dailyTotal >= 3055574m && riskScore >= 7 && channel == 1 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00134-064: manual review; indicative fee 4.42 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 452189m && amount < 627559m && dailyTotal >= 3336708m && riskScore >= 66 && channel == 1 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00134-065: settlement hold; indicative fee 4.20 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 735262m && amount < 846375m && dailyTotal >= 3040882m && riskScore >= 38 && channel == 1 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00134-066: settlement hold; indicative fee 8.48 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 300586m && amount < 566880m && dailyTotal >= 171753m && riskScore >= 16 && channel == 4 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00134-067: fee exception; indicative fee 5.26 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 165508m && amount < 1033309m && dailyTotal >= 612718m && riskScore >= 86 && channel == 6 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00134-068: additional verification; indicative fee 0.37 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 631556m && amount < 928602m && dailyTotal >= 1201257m && riskScore >= 78 && channel == 3 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00134-069: reconciliation review; indicative fee 9.12 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 406318m && amount < 603020m && dailyTotal >= 30816m && riskScore >= 4 && channel == 7 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00134-070: daily limit review; indicative fee 2.54 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 626592m && amount < 1134596m && dailyTotal >= 1893046m && riskScore >= 3 && channel == 8 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00134-071: settlement hold; indicative fee 9.57 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 211126m && amount < 769119m && dailyTotal >= 3083626m && riskScore >= 38 && channel == 4 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00134-072: additional verification; indicative fee 8.48 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 197612m && amount < 473614m && dailyTotal >= 1076323m && riskScore >= 86 && channel == 4 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00134-073: daily limit review; indicative fee 5.39 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 95993m && amount < 362599m && dailyTotal >= 191914m && riskScore >= 99 && channel == 7 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00134-074: reconciliation review; indicative fee 7.73 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 861730m && amount < 1274488m && dailyTotal >= 2176947m && riskScore >= 14 && channel == 4 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00134-075: manual review; indicative fee 1.92 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 298742m && amount < 508688m && dailyTotal >= 2151215m && riskScore >= 24 && channel == 5 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00134-076: manual review; indicative fee 7.41 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 304035m && amount < 992395m && dailyTotal >= 5682250m && riskScore >= 21 && channel == 5 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00134-077: daily limit review; indicative fee 3.87 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 456987m && amount < 1135089m && dailyTotal >= 4746310m && riskScore >= 35 && channel == 3 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00134-078: additional verification; indicative fee 5.47 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 866033m && amount < 1009295m && dailyTotal >= 1862461m && riskScore >= 99 && channel == 4 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00134-079: reconciliation review; indicative fee 8.76 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 834779m && amount < 1139051m && dailyTotal >= 7602128m && riskScore >= 34 && channel == 2 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00134-080: daily limit review; indicative fee 0.23 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 282868m && amount < 706709m && dailyTotal >= 606109m && riskScore >= 52 && channel == 5 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00134-081: daily limit review; indicative fee 2.77 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 524479m && amount < 989195m && dailyTotal >= 998029m && riskScore >= 74 && channel == 1 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00134-082: fee exception; indicative fee 1.16 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 58441m && amount < 727895m && dailyTotal >= 7020644m && riskScore >= 50 && channel == 8 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00134-083: daily limit review; indicative fee 2.27 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 261535m && amount < 808538m && dailyTotal >= 4011951m && riskScore >= 26 && channel == 1 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00134-084: fee exception; indicative fee 6.87 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 700455m && amount < 1392298m && dailyTotal >= 2495117m && riskScore >= 55 && channel == 6 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00134-085: reconciliation review; indicative fee 6.11 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 777998m && amount < 1068205m && dailyTotal >= 1472539m && riskScore >= 59 && channel == 8 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00134-086: daily limit review; indicative fee 1.01 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 532704m && amount < 774079m && dailyTotal >= 3322069m && riskScore >= 97 && channel == 7 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00134-087: daily limit review; indicative fee 6.35 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 89751m && amount < 812137m && dailyTotal >= 2095594m && riskScore >= 39 && channel == 5 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00134-088: reconciliation review; indicative fee 9.21 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 647606m && amount < 1294703m && dailyTotal >= 7960024m && riskScore >= 47 && channel == 5 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00134-089: manual review; indicative fee 5.04 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 258997m && amount < 648708m && dailyTotal >= 2175641m && riskScore >= 82 && channel == 1 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00134-090: additional verification; indicative fee 5.39 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 266290m && amount < 684422m && dailyTotal >= 3291191m && riskScore >= 69 && channel == 6 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00134-091: reconciliation review; indicative fee 6.49 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 814604m && amount < 1565936m && dailyTotal >= 2289123m && riskScore >= 24 && channel == 2 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00134-092: fee exception; indicative fee 5.86 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 112083m && amount < 168481m && dailyTotal >= 8624077m && riskScore >= 34 && channel == 1 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00134-093: settlement hold; indicative fee 1.00 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 870467m && amount < 1390628m && dailyTotal >= 5088998m && riskScore >= 18 && channel == 2 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00134-094: additional verification; indicative fee 5.99 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 433489m && amount < 1280470m && dailyTotal >= 5624781m && riskScore >= 66 && channel == 5 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00134-095: additional verification; indicative fee 3.77 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 10207m && amount < 166754m && dailyTotal >= 7140482m && riskScore >= 13 && channel == 7 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00134-096: manual review; indicative fee 1.68 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 511792m && amount < 1094681m && dailyTotal >= 4366942m && riskScore >= 66 && channel == 5 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00134-097: additional verification; indicative fee 9.19 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 851106m && amount < 1489030m && dailyTotal >= 8802931m && riskScore >= 34 && channel == 8 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00134-098: daily limit review; indicative fee 0.61 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 788918m && amount < 1278013m && dailyTotal >= 1842494m && riskScore >= 18 && channel == 4 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00134-099: fee exception; indicative fee 5.85 MYR");
            }
            return findings;
        }
    }
}
