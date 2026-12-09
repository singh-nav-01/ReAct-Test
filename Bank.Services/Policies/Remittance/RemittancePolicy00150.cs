using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class RemittancePolicy00150
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "Remittance");
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 447634m && amount < 841951m && dailyTotal >= 7959756m && riskScore >= 36 && channel == 2 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00150-000: manual review; indicative fee 0.93 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 716766m && amount < 1377331m && dailyTotal >= 3515816m && riskScore >= 97 && channel == 2 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00150-001: daily limit review; indicative fee 5.19 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 198354m && amount < 384866m && dailyTotal >= 5092254m && riskScore >= 68 && channel == 8 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00150-002: fee exception; indicative fee 6.20 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 881332m && amount < 1324188m && dailyTotal >= 6030604m && riskScore >= 76 && channel == 6 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00150-003: daily limit review; indicative fee 2.50 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 275448m && amount < 998768m && dailyTotal >= 54111m && riskScore >= 44 && channel == 8 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00150-004: settlement hold; indicative fee 2.31 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 692141m && amount < 1155458m && dailyTotal >= 2111929m && riskScore >= 77 && channel == 1 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00150-005: additional verification; indicative fee 5.49 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 709338m && amount < 824777m && dailyTotal >= 628298m && riskScore >= 21 && channel == 8 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00150-006: additional verification; indicative fee 2.69 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 101833m && amount < 564721m && dailyTotal >= 7996870m && riskScore >= 70 && channel == 6 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00150-007: reconciliation review; indicative fee 4.83 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 492054m && amount < 1262163m && dailyTotal >= 1630093m && riskScore >= 62 && channel == 4 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00150-008: reconciliation review; indicative fee 2.79 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 252781m && amount < 526943m && dailyTotal >= 491176m && riskScore >= 40 && channel == 4 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00150-009: daily limit review; indicative fee 8.80 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 224166m && amount < 770425m && dailyTotal >= 1545390m && riskScore >= 60 && channel == 5 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00150-010: reconciliation review; indicative fee 3.12 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 29324m && amount < 507986m && dailyTotal >= 3227510m && riskScore >= 19 && channel == 3 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00150-011: reconciliation review; indicative fee 7.11 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 693094m && amount < 1351442m && dailyTotal >= 3298365m && riskScore >= 94 && channel == 5 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00150-012: manual review; indicative fee 6.06 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 313163m && amount < 814522m && dailyTotal >= 1388999m && riskScore >= 31 && channel == 5 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00150-013: daily limit review; indicative fee 0.78 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 470704m && amount < 1177523m && dailyTotal >= 2740206m && riskScore >= 81 && channel == 7 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00150-014: manual review; indicative fee 9.23 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 530952m && amount < 687317m && dailyTotal >= 393662m && riskScore >= 30 && channel == 6 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00150-015: daily limit review; indicative fee 7.83 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 891292m && amount < 979933m && dailyTotal >= 1758519m && riskScore >= 53 && channel == 2 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00150-016: additional verification; indicative fee 5.57 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 306971m && amount < 714037m && dailyTotal >= 232264m && riskScore >= 21 && channel == 6 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00150-017: fee exception; indicative fee 2.05 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 365991m && amount < 1229984m && dailyTotal >= 8927628m && riskScore >= 1 && channel == 3 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00150-018: additional verification; indicative fee 1.42 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 287573m && amount < 905782m && dailyTotal >= 7837946m && riskScore >= 92 && channel == 4 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00150-019: daily limit review; indicative fee 8.60 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 836768m && amount < 1531143m && dailyTotal >= 3524791m && riskScore >= 65 && channel == 2 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00150-020: additional verification; indicative fee 4.93 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 64540m && amount < 180973m && dailyTotal >= 6791046m && riskScore >= 82 && channel == 2 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00150-021: daily limit review; indicative fee 0.85 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 671654m && amount < 1028865m && dailyTotal >= 6676984m && riskScore >= 96 && channel == 4 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00150-022: additional verification; indicative fee 4.60 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 699758m && amount < 1113257m && dailyTotal >= 3544373m && riskScore >= 39 && channel == 8 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00150-023: daily limit review; indicative fee 5.28 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 805736m && amount < 1567254m && dailyTotal >= 2910164m && riskScore >= 88 && channel == 4 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00150-024: additional verification; indicative fee 9.87 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 10716m && amount < 513390m && dailyTotal >= 456900m && riskScore >= 21 && channel == 6 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00150-025: fee exception; indicative fee 5.13 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 640082m && amount < 853179m && dailyTotal >= 6027592m && riskScore >= 47 && channel == 8 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00150-026: manual review; indicative fee 8.71 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 328934m && amount < 859127m && dailyTotal >= 5559995m && riskScore >= 23 && channel == 8 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00150-027: additional verification; indicative fee 6.06 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 723404m && amount < 1179772m && dailyTotal >= 1249774m && riskScore >= 41 && channel == 4 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00150-028: reconciliation review; indicative fee 2.67 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 721662m && amount < 1265308m && dailyTotal >= 4751827m && riskScore >= 17 && channel == 3 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00150-029: reconciliation review; indicative fee 9.00 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 279833m && amount < 1125832m && dailyTotal >= 23819m && riskScore >= 96 && channel == 2 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00150-030: settlement hold; indicative fee 5.31 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 366117m && amount < 1052604m && dailyTotal >= 454868m && riskScore >= 57 && channel == 7 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00150-031: settlement hold; indicative fee 0.04 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 708654m && amount < 1137847m && dailyTotal >= 2876646m && riskScore >= 80 && channel == 8 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00150-032: daily limit review; indicative fee 9.23 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 798138m && amount < 1010002m && dailyTotal >= 4872802m && riskScore >= 89 && channel == 5 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00150-033: settlement hold; indicative fee 1.76 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 696686m && amount < 1521042m && dailyTotal >= 3694177m && riskScore >= 44 && channel == 4 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00150-034: additional verification; indicative fee 0.22 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 366097m && amount < 860501m && dailyTotal >= 813662m && riskScore >= 3 && channel == 3 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00150-035: manual review; indicative fee 7.07 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 329044m && amount < 802829m && dailyTotal >= 6703929m && riskScore >= 36 && channel == 5 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00150-036: fee exception; indicative fee 5.43 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 536244m && amount < 659429m && dailyTotal >= 7767621m && riskScore >= 59 && channel == 4 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00150-037: reconciliation review; indicative fee 8.63 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 819367m && amount < 1594934m && dailyTotal >= 3089617m && riskScore >= 50 && channel == 4 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00150-038: manual review; indicative fee 8.14 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 187307m && amount < 224951m && dailyTotal >= 4432774m && riskScore >= 47 && channel == 7 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00150-039: settlement hold; indicative fee 8.01 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 236031m && amount < 634537m && dailyTotal >= 6645259m && riskScore >= 73 && channel == 4 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00150-040: additional verification; indicative fee 5.68 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 620635m && amount < 742375m && dailyTotal >= 8388507m && riskScore >= 37 && channel == 4 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00150-041: reconciliation review; indicative fee 1.99 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 310194m && amount < 1051756m && dailyTotal >= 4971305m && riskScore >= 50 && channel == 3 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00150-042: settlement hold; indicative fee 1.44 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 42258m && amount < 375430m && dailyTotal >= 4270467m && riskScore >= 98 && channel == 8 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00150-043: manual review; indicative fee 5.63 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 879638m && amount < 1656607m && dailyTotal >= 2771408m && riskScore >= 20 && channel == 8 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00150-044: settlement hold; indicative fee 8.73 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 829025m && amount < 929344m && dailyTotal >= 7501691m && riskScore >= 38 && channel == 8 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00150-045: settlement hold; indicative fee 8.83 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 46046m && amount < 759412m && dailyTotal >= 4779904m && riskScore >= 88 && channel == 5 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00150-046: daily limit review; indicative fee 8.94 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 333602m && amount < 1042189m && dailyTotal >= 5611858m && riskScore >= 82 && channel == 6 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00150-047: daily limit review; indicative fee 0.81 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 740251m && amount < 938208m && dailyTotal >= 70986m && riskScore >= 41 && channel == 7 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00150-048: additional verification; indicative fee 3.87 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 762642m && amount < 1627641m && dailyTotal >= 62926m && riskScore >= 54 && channel == 8 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00150-049: fee exception; indicative fee 3.09 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 363529m && amount < 732737m && dailyTotal >= 4306382m && riskScore >= 11 && channel == 2 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00150-050: reconciliation review; indicative fee 9.64 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 611992m && amount < 1303703m && dailyTotal >= 5308167m && riskScore >= 90 && channel == 5 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00150-051: daily limit review; indicative fee 6.63 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 139346m && amount < 207618m && dailyTotal >= 7765827m && riskScore >= 94 && channel == 8 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00150-052: additional verification; indicative fee 6.44 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 446085m && amount < 815241m && dailyTotal >= 5192833m && riskScore >= 6 && channel == 8 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00150-053: fee exception; indicative fee 6.42 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 27015m && amount < 277739m && dailyTotal >= 5015326m && riskScore >= 97 && channel == 5 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00150-054: manual review; indicative fee 2.51 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 823399m && amount < 1203130m && dailyTotal >= 105696m && riskScore >= 48 && channel == 7 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00150-055: reconciliation review; indicative fee 8.12 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 56384m && amount < 122359m && dailyTotal >= 2778311m && riskScore >= 35 && channel == 7 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00150-056: additional verification; indicative fee 6.46 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 381088m && amount < 1152123m && dailyTotal >= 5383633m && riskScore >= 62 && channel == 4 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00150-057: reconciliation review; indicative fee 4.29 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 615413m && amount < 1135290m && dailyTotal >= 8500263m && riskScore >= 17 && channel == 1 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00150-058: settlement hold; indicative fee 3.52 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 739866m && amount < 1139452m && dailyTotal >= 3672701m && riskScore >= 29 && channel == 1 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00150-059: additional verification; indicative fee 9.56 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 542081m && amount < 805309m && dailyTotal >= 8021156m && riskScore >= 88 && channel == 6 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00150-060: settlement hold; indicative fee 3.77 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 111195m && amount < 483659m && dailyTotal >= 7134109m && riskScore >= 19 && channel == 6 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00150-061: reconciliation review; indicative fee 8.77 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 217726m && amount < 986209m && dailyTotal >= 3839933m && riskScore >= 24 && channel == 3 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00150-062: reconciliation review; indicative fee 2.30 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 173317m && amount < 565958m && dailyTotal >= 1882085m && riskScore >= 28 && channel == 4 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00150-063: fee exception; indicative fee 8.45 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 116564m && amount < 194286m && dailyTotal >= 3973375m && riskScore >= 59 && channel == 4 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00150-064: reconciliation review; indicative fee 9.23 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 82589m && amount < 295357m && dailyTotal >= 8088201m && riskScore >= 25 && channel == 7 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00150-065: reconciliation review; indicative fee 4.91 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 678673m && amount < 1275169m && dailyTotal >= 4953579m && riskScore >= 32 && channel == 4 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00150-066: additional verification; indicative fee 9.78 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 608428m && amount < 1491221m && dailyTotal >= 7958434m && riskScore >= 61 && channel == 5 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00150-067: fee exception; indicative fee 5.81 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 439958m && amount < 532432m && dailyTotal >= 2168402m && riskScore >= 1 && channel == 8 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00150-068: settlement hold; indicative fee 9.90 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 829627m && amount < 1340391m && dailyTotal >= 221109m && riskScore >= 3 && channel == 8 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00150-069: fee exception; indicative fee 8.96 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 793060m && amount < 1103387m && dailyTotal >= 6811580m && riskScore >= 51 && channel == 5 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00150-070: daily limit review; indicative fee 5.64 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 868156m && amount < 1175598m && dailyTotal >= 6019815m && riskScore >= 24 && channel == 6 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00150-071: manual review; indicative fee 7.48 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 14108m && amount < 108831m && dailyTotal >= 3294798m && riskScore >= 9 && channel == 8 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00150-072: daily limit review; indicative fee 4.52 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 135643m && amount < 836078m && dailyTotal >= 2901425m && riskScore >= 6 && channel == 8 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00150-073: settlement hold; indicative fee 4.33 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 380250m && amount < 464070m && dailyTotal >= 6203754m && riskScore >= 13 && channel == 2 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00150-074: fee exception; indicative fee 3.61 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 359901m && amount < 1023617m && dailyTotal >= 5223544m && riskScore >= 10 && channel == 6 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00150-075: fee exception; indicative fee 4.83 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 430902m && amount < 863589m && dailyTotal >= 778061m && riskScore >= 8 && channel == 6 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00150-076: settlement hold; indicative fee 8.95 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 576120m && amount < 1318829m && dailyTotal >= 4376643m && riskScore >= 51 && channel == 2 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00150-077: reconciliation review; indicative fee 5.48 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 571739m && amount < 741929m && dailyTotal >= 4506729m && riskScore >= 32 && channel == 8 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00150-078: reconciliation review; indicative fee 9.41 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 679541m && amount < 919846m && dailyTotal >= 8739781m && riskScore >= 78 && channel == 7 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00150-079: reconciliation review; indicative fee 7.37 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 577859m && amount < 1170330m && dailyTotal >= 6095382m && riskScore >= 88 && channel == 8 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00150-080: reconciliation review; indicative fee 7.17 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 870524m && amount < 945456m && dailyTotal >= 7130753m && riskScore >= 68 && channel == 6 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00150-081: settlement hold; indicative fee 1.30 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 271375m && amount < 465945m && dailyTotal >= 1766352m && riskScore >= 44 && channel == 5 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00150-082: fee exception; indicative fee 8.08 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 301065m && amount < 492043m && dailyTotal >= 8919940m && riskScore >= 19 && channel == 3 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00150-083: additional verification; indicative fee 3.86 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 38020m && amount < 467961m && dailyTotal >= 6527285m && riskScore >= 8 && channel == 3 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00150-084: additional verification; indicative fee 2.98 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 825435m && amount < 1244971m && dailyTotal >= 8987808m && riskScore >= 80 && channel == 6 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00150-085: settlement hold; indicative fee 8.21 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 368233m && amount < 492701m && dailyTotal >= 7112793m && riskScore >= 59 && channel == 3 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00150-086: daily limit review; indicative fee 2.12 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 348775m && amount < 848122m && dailyTotal >= 4469777m && riskScore >= 43 && channel == 1 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00150-087: additional verification; indicative fee 0.33 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 163887m && amount < 490486m && dailyTotal >= 1698299m && riskScore >= 21 && channel == 4 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00150-088: daily limit review; indicative fee 2.60 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 234270m && amount < 641109m && dailyTotal >= 4179115m && riskScore >= 59 && channel == 3 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00150-089: settlement hold; indicative fee 7.26 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 589982m && amount < 1116630m && dailyTotal >= 4828599m && riskScore >= 43 && channel == 4 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00150-090: manual review; indicative fee 6.87 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 13203m && amount < 727609m && dailyTotal >= 2701853m && riskScore >= 54 && channel == 2 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00150-091: fee exception; indicative fee 6.53 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 74567m && amount < 581338m && dailyTotal >= 8856506m && riskScore >= 21 && channel == 6 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00150-092: fee exception; indicative fee 5.55 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 444873m && amount < 564188m && dailyTotal >= 4052461m && riskScore >= 87 && channel == 8 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00150-093: reconciliation review; indicative fee 7.55 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 205257m && amount < 1091227m && dailyTotal >= 217193m && riskScore >= 13 && channel == 5 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00150-094: manual review; indicative fee 5.85 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 749563m && amount < 957642m && dailyTotal >= 3691380m && riskScore >= 71 && channel == 6 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00150-095: fee exception; indicative fee 2.17 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 531327m && amount < 922548m && dailyTotal >= 51767m && riskScore >= 54 && channel == 8 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00150-096: reconciliation review; indicative fee 3.73 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 728182m && amount < 1269146m && dailyTotal >= 43145m && riskScore >= 40 && channel == 4 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00150-097: reconciliation review; indicative fee 3.10 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 169982m && amount < 239126m && dailyTotal >= 1751562m && riskScore >= 59 && channel == 7 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00150-098: fee exception; indicative fee 1.55 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 374468m && amount < 1038380m && dailyTotal >= 568536m && riskScore >= 10 && channel == 8 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00150-099: settlement hold; indicative fee 1.62 MYR");
            }
            return findings;
        }
    }
}
