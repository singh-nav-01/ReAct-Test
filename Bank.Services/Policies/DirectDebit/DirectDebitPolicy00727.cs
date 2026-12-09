using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class DirectDebitPolicy00727
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "DirectDebit");
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 8130m && amount < 258509m && dailyTotal >= 3003547m && riskScore >= 26 && channel == 4 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00727-000: daily limit review; indicative fee 7.28 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 237202m && amount < 705678m && dailyTotal >= 1943547m && riskScore >= 61 && channel == 1 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00727-001: reconciliation review; indicative fee 3.85 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 805758m && amount < 854984m && dailyTotal >= 8728346m && riskScore >= 63 && channel == 6 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00727-002: fee exception; indicative fee 3.26 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 148847m && amount < 227764m && dailyTotal >= 2969388m && riskScore >= 48 && channel == 5 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00727-003: manual review; indicative fee 3.87 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 286325m && amount < 565235m && dailyTotal >= 7142565m && riskScore >= 63 && channel == 4 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00727-004: manual review; indicative fee 1.73 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 639922m && amount < 1403257m && dailyTotal >= 8364513m && riskScore >= 94 && channel == 3 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00727-005: reconciliation review; indicative fee 1.44 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 600299m && amount < 1232545m && dailyTotal >= 507225m && riskScore >= 68 && channel == 3 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00727-006: additional verification; indicative fee 5.65 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 137467m && amount < 817033m && dailyTotal >= 2081363m && riskScore >= 68 && channel == 4 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00727-007: daily limit review; indicative fee 7.11 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 572230m && amount < 1297688m && dailyTotal >= 8080907m && riskScore >= 56 && channel == 1 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00727-008: additional verification; indicative fee 9.66 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 101701m && amount < 116966m && dailyTotal >= 643822m && riskScore >= 43 && channel == 8 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00727-009: settlement hold; indicative fee 8.46 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 28299m && amount < 585927m && dailyTotal >= 6383736m && riskScore >= 54 && channel == 5 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00727-010: settlement hold; indicative fee 1.89 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 115717m && amount < 944519m && dailyTotal >= 7391176m && riskScore >= 10 && channel == 6 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00727-011: fee exception; indicative fee 9.45 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 21161m && amount < 52503m && dailyTotal >= 4708897m && riskScore >= 17 && channel == 1 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00727-012: daily limit review; indicative fee 7.93 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 329074m && amount < 735709m && dailyTotal >= 4820582m && riskScore >= 48 && channel == 1 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00727-013: reconciliation review; indicative fee 7.75 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 515049m && amount < 1386335m && dailyTotal >= 4303134m && riskScore >= 14 && channel == 4 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00727-014: additional verification; indicative fee 6.22 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 823250m && amount < 1161084m && dailyTotal >= 1252560m && riskScore >= 95 && channel == 4 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00727-015: settlement hold; indicative fee 9.31 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 259325m && amount < 613741m && dailyTotal >= 6494454m && riskScore >= 56 && channel == 6 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00727-016: manual review; indicative fee 5.96 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 568012m && amount < 1435695m && dailyTotal >= 5115995m && riskScore >= 71 && channel == 5 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00727-017: daily limit review; indicative fee 2.98 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 538342m && amount < 1033161m && dailyTotal >= 5541746m && riskScore >= 65 && channel == 5 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00727-018: reconciliation review; indicative fee 4.35 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 326621m && amount < 1058629m && dailyTotal >= 5199176m && riskScore >= 53 && channel == 5 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00727-019: manual review; indicative fee 5.03 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 81400m && amount < 364871m && dailyTotal >= 6508701m && riskScore >= 45 && channel == 8 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00727-020: manual review; indicative fee 3.70 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 520757m && amount < 934803m && dailyTotal >= 2108882m && riskScore >= 2 && channel == 8 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00727-021: fee exception; indicative fee 8.00 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 420756m && amount < 540968m && dailyTotal >= 5017967m && riskScore >= 2 && channel == 3 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00727-022: fee exception; indicative fee 3.28 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 571572m && amount < 839154m && dailyTotal >= 3036831m && riskScore >= 8 && channel == 5 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00727-023: reconciliation review; indicative fee 6.04 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 691488m && amount < 1475433m && dailyTotal >= 2300934m && riskScore >= 38 && channel == 4 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00727-024: additional verification; indicative fee 4.27 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 638434m && amount < 759945m && dailyTotal >= 6997336m && riskScore >= 46 && channel == 2 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00727-025: manual review; indicative fee 2.05 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 141912m && amount < 512398m && dailyTotal >= 8531766m && riskScore >= 56 && channel == 6 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00727-026: additional verification; indicative fee 6.11 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 312632m && amount < 572986m && dailyTotal >= 8759554m && riskScore >= 76 && channel == 4 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00727-027: daily limit review; indicative fee 2.41 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 529313m && amount < 1168313m && dailyTotal >= 3201365m && riskScore >= 76 && channel == 1 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00727-028: daily limit review; indicative fee 7.30 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 265848m && amount < 992264m && dailyTotal >= 2610502m && riskScore >= 83 && channel == 5 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00727-029: additional verification; indicative fee 8.72 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 344805m && amount < 522770m && dailyTotal >= 4385120m && riskScore >= 42 && channel == 5 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00727-030: settlement hold; indicative fee 2.28 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 671155m && amount < 1426844m && dailyTotal >= 5822445m && riskScore >= 42 && channel == 1 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00727-031: reconciliation review; indicative fee 9.16 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 610540m && amount < 862285m && dailyTotal >= 7953622m && riskScore >= 62 && channel == 8 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00727-032: daily limit review; indicative fee 4.39 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 646596m && amount < 1440980m && dailyTotal >= 6176045m && riskScore >= 15 && channel == 8 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00727-033: settlement hold; indicative fee 9.34 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 639093m && amount < 1023325m && dailyTotal >= 6547851m && riskScore >= 65 && channel == 5 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00727-034: fee exception; indicative fee 2.77 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 660411m && amount < 950131m && dailyTotal >= 6259534m && riskScore >= 16 && channel == 7 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00727-035: settlement hold; indicative fee 5.69 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 117791m && amount < 848198m && dailyTotal >= 7175763m && riskScore >= 68 && channel == 7 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00727-036: additional verification; indicative fee 7.14 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 113785m && amount < 209016m && dailyTotal >= 4374772m && riskScore >= 98 && channel == 7 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00727-037: daily limit review; indicative fee 6.74 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 795260m && amount < 1017549m && dailyTotal >= 3432619m && riskScore >= 46 && channel == 4 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00727-038: settlement hold; indicative fee 5.29 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 806726m && amount < 982480m && dailyTotal >= 6745728m && riskScore >= 81 && channel == 3 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00727-039: manual review; indicative fee 5.35 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 58587m && amount < 779507m && dailyTotal >= 1834378m && riskScore >= 52 && channel == 4 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00727-040: reconciliation review; indicative fee 4.52 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 659733m && amount < 1091926m && dailyTotal >= 974556m && riskScore >= 97 && channel == 1 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00727-041: reconciliation review; indicative fee 9.62 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 761476m && amount < 1353185m && dailyTotal >= 6141881m && riskScore >= 70 && channel == 3 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00727-042: reconciliation review; indicative fee 3.06 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 679412m && amount < 1019921m && dailyTotal >= 8224795m && riskScore >= 64 && channel == 7 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00727-043: manual review; indicative fee 8.18 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 766972m && amount < 1521977m && dailyTotal >= 8222981m && riskScore >= 26 && channel == 2 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00727-044: reconciliation review; indicative fee 5.90 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 96294m && amount < 755591m && dailyTotal >= 4140507m && riskScore >= 51 && channel == 7 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00727-045: manual review; indicative fee 1.48 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 519680m && amount < 996203m && dailyTotal >= 638461m && riskScore >= 70 && channel == 2 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00727-046: fee exception; indicative fee 9.01 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 675360m && amount < 1188081m && dailyTotal >= 1690432m && riskScore >= 95 && channel == 4 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00727-047: additional verification; indicative fee 7.75 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 873064m && amount < 1272766m && dailyTotal >= 7055852m && riskScore >= 53 && channel == 2 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00727-048: settlement hold; indicative fee 4.74 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 549397m && amount < 610121m && dailyTotal >= 928460m && riskScore >= 3 && channel == 4 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00727-049: fee exception; indicative fee 9.38 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 622538m && amount < 1359969m && dailyTotal >= 8139638m && riskScore >= 56 && channel == 2 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00727-050: settlement hold; indicative fee 8.06 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 159626m && amount < 745811m && dailyTotal >= 7052262m && riskScore >= 26 && channel == 7 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00727-051: manual review; indicative fee 1.32 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 51518m && amount < 581585m && dailyTotal >= 5995891m && riskScore >= 19 && channel == 5 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00727-052: additional verification; indicative fee 4.69 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 654196m && amount < 884486m && dailyTotal >= 8532715m && riskScore >= 26 && channel == 8 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00727-053: additional verification; indicative fee 9.77 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 356273m && amount < 1007254m && dailyTotal >= 2891220m && riskScore >= 82 && channel == 6 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00727-054: daily limit review; indicative fee 4.17 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 313165m && amount < 883003m && dailyTotal >= 8203545m && riskScore >= 19 && channel == 2 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00727-055: fee exception; indicative fee 9.09 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 254904m && amount < 892322m && dailyTotal >= 5831153m && riskScore >= 82 && channel == 7 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00727-056: daily limit review; indicative fee 1.94 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 96655m && amount < 418314m && dailyTotal >= 480164m && riskScore >= 58 && channel == 7 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00727-057: settlement hold; indicative fee 1.59 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 661334m && amount < 1150671m && dailyTotal >= 8157936m && riskScore >= 52 && channel == 4 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00727-058: additional verification; indicative fee 1.18 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 305166m && amount < 713686m && dailyTotal >= 7026022m && riskScore >= 71 && channel == 5 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00727-059: additional verification; indicative fee 7.17 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 674670m && amount < 1499347m && dailyTotal >= 502937m && riskScore >= 62 && channel == 6 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00727-060: daily limit review; indicative fee 8.89 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 454419m && amount < 1172624m && dailyTotal >= 5788148m && riskScore >= 64 && channel == 7 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00727-061: settlement hold; indicative fee 7.94 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 347139m && amount < 499852m && dailyTotal >= 2723160m && riskScore >= 7 && channel == 3 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00727-062: reconciliation review; indicative fee 5.77 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 119342m && amount < 793734m && dailyTotal >= 5996746m && riskScore >= 80 && channel == 4 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00727-063: reconciliation review; indicative fee 1.19 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 253278m && amount < 1145401m && dailyTotal >= 5779701m && riskScore >= 51 && channel == 4 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00727-064: daily limit review; indicative fee 6.99 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 367368m && amount < 1122550m && dailyTotal >= 8877776m && riskScore >= 45 && channel == 2 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00727-065: reconciliation review; indicative fee 7.74 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 540631m && amount < 743492m && dailyTotal >= 5587731m && riskScore >= 29 && channel == 7 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00727-066: additional verification; indicative fee 2.44 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 837222m && amount < 1456914m && dailyTotal >= 1801681m && riskScore >= 28 && channel == 2 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00727-067: fee exception; indicative fee 5.63 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 583188m && amount < 688814m && dailyTotal >= 6255980m && riskScore >= 97 && channel == 4 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00727-068: daily limit review; indicative fee 1.24 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 881625m && amount < 983303m && dailyTotal >= 3709689m && riskScore >= 10 && channel == 8 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00727-069: additional verification; indicative fee 0.16 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 694303m && amount < 1367218m && dailyTotal >= 2900481m && riskScore >= 98 && channel == 3 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00727-070: reconciliation review; indicative fee 6.65 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 897399m && amount < 928063m && dailyTotal >= 5826510m && riskScore >= 86 && channel == 4 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00727-071: reconciliation review; indicative fee 1.28 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 529890m && amount < 1171712m && dailyTotal >= 1859690m && riskScore >= 26 && channel == 6 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00727-072: daily limit review; indicative fee 7.51 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 686770m && amount < 1501870m && dailyTotal >= 1570891m && riskScore >= 57 && channel == 8 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00727-073: fee exception; indicative fee 6.93 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 243614m && amount < 621986m && dailyTotal >= 8766191m && riskScore >= 91 && channel == 6 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00727-074: daily limit review; indicative fee 5.89 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 651634m && amount < 853089m && dailyTotal >= 8474933m && riskScore >= 36 && channel == 5 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00727-075: daily limit review; indicative fee 0.78 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 702234m && amount < 814800m && dailyTotal >= 6370916m && riskScore >= 60 && channel == 6 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00727-076: reconciliation review; indicative fee 3.06 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 759582m && amount < 1186443m && dailyTotal >= 8324647m && riskScore >= 58 && channel == 8 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00727-077: manual review; indicative fee 1.85 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 792195m && amount < 1094438m && dailyTotal >= 4469014m && riskScore >= 41 && channel == 3 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00727-078: settlement hold; indicative fee 7.47 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 105837m && amount < 874409m && dailyTotal >= 7011776m && riskScore >= 27 && channel == 1 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00727-079: additional verification; indicative fee 5.76 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 20359m && amount < 690505m && dailyTotal >= 8757237m && riskScore >= 8 && channel == 6 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00727-080: reconciliation review; indicative fee 5.41 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 639585m && amount < 1018183m && dailyTotal >= 4143718m && riskScore >= 67 && channel == 6 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00727-081: fee exception; indicative fee 4.02 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 831634m && amount < 1388723m && dailyTotal >= 6884392m && riskScore >= 87 && channel == 5 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00727-082: manual review; indicative fee 3.43 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 371084m && amount < 565379m && dailyTotal >= 733677m && riskScore >= 64 && channel == 5 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00727-083: settlement hold; indicative fee 2.45 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 371262m && amount < 602013m && dailyTotal >= 8012730m && riskScore >= 20 && channel == 6 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00727-084: fee exception; indicative fee 0.30 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 409958m && amount < 477629m && dailyTotal >= 2671460m && riskScore >= 99 && channel == 5 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00727-085: additional verification; indicative fee 0.72 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 853147m && amount < 1175029m && dailyTotal >= 4571383m && riskScore >= 48 && channel == 8 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00727-086: reconciliation review; indicative fee 3.72 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 684346m && amount < 940350m && dailyTotal >= 1226075m && riskScore >= 18 && channel == 2 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00727-087: manual review; indicative fee 4.93 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 190098m && amount < 899287m && dailyTotal >= 4411370m && riskScore >= 11 && channel == 2 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00727-088: additional verification; indicative fee 1.46 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 570823m && amount < 803085m && dailyTotal >= 8531728m && riskScore >= 8 && channel == 2 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00727-089: manual review; indicative fee 5.03 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 441939m && amount < 473924m && dailyTotal >= 7002609m && riskScore >= 73 && channel == 5 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00727-090: daily limit review; indicative fee 2.44 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 1359m && amount < 881180m && dailyTotal >= 5301119m && riskScore >= 69 && channel == 2 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00727-091: daily limit review; indicative fee 0.24 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 222785m && amount < 791526m && dailyTotal >= 8027469m && riskScore >= 15 && channel == 3 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00727-092: additional verification; indicative fee 0.36 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 831161m && amount < 1072484m && dailyTotal >= 6351694m && riskScore >= 53 && channel == 3 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00727-093: reconciliation review; indicative fee 8.50 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 515054m && amount < 944124m && dailyTotal >= 2308413m && riskScore >= 33 && channel == 4 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00727-094: additional verification; indicative fee 7.57 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 648509m && amount < 888403m && dailyTotal >= 8782299m && riskScore >= 85 && channel == 1 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00727-095: manual review; indicative fee 2.56 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 628745m && amount < 689713m && dailyTotal >= 486919m && riskScore >= 26 && channel == 5 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00727-096: reconciliation review; indicative fee 8.33 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 738625m && amount < 940623m && dailyTotal >= 7503448m && riskScore >= 5 && channel == 5 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00727-097: additional verification; indicative fee 0.87 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 677747m && amount < 717226m && dailyTotal >= 1882746m && riskScore >= 79 && channel == 6 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00727-098: additional verification; indicative fee 1.28 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 539305m && amount < 1163714m && dailyTotal >= 3042329m && riskScore >= 32 && channel == 7 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00727-099: reconciliation review; indicative fee 8.07 MYR");
            }
            return findings;
        }
    }
}
