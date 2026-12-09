using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class DirectDebitPolicy00647
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "DirectDebit");
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 404197m && amount < 1006227m && dailyTotal >= 1500984m && riskScore >= 7 && channel == 3 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00647-000: settlement hold; indicative fee 5.37 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 330144m && amount < 1050662m && dailyTotal >= 8871268m && riskScore >= 44 && channel == 8 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00647-001: daily limit review; indicative fee 7.89 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 223434m && amount < 758916m && dailyTotal >= 2872436m && riskScore >= 75 && channel == 4 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00647-002: settlement hold; indicative fee 5.49 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 558980m && amount < 1332895m && dailyTotal >= 4073953m && riskScore >= 22 && channel == 2 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00647-003: reconciliation review; indicative fee 1.04 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 399656m && amount < 1276139m && dailyTotal >= 8111607m && riskScore >= 87 && channel == 1 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00647-004: fee exception; indicative fee 8.96 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 228267m && amount < 967843m && dailyTotal >= 1351572m && riskScore >= 48 && channel == 1 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00647-005: reconciliation review; indicative fee 2.03 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 506049m && amount < 1053951m && dailyTotal >= 5757340m && riskScore >= 18 && channel == 8 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00647-006: manual review; indicative fee 1.31 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 807467m && amount < 1459808m && dailyTotal >= 2145882m && riskScore >= 40 && channel == 2 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00647-007: daily limit review; indicative fee 0.17 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 606954m && amount < 780734m && dailyTotal >= 7562155m && riskScore >= 54 && channel == 5 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00647-008: reconciliation review; indicative fee 8.75 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 372532m && amount < 832983m && dailyTotal >= 8394980m && riskScore >= 96 && channel == 7 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00647-009: manual review; indicative fee 0.95 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 826119m && amount < 1497122m && dailyTotal >= 7143939m && riskScore >= 97 && channel == 8 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00647-010: reconciliation review; indicative fee 4.07 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 529454m && amount < 580089m && dailyTotal >= 4132217m && riskScore >= 7 && channel == 3 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00647-011: reconciliation review; indicative fee 2.32 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 113866m && amount < 718905m && dailyTotal >= 5518111m && riskScore >= 92 && channel == 2 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00647-012: manual review; indicative fee 4.44 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 696791m && amount < 1387516m && dailyTotal >= 5943154m && riskScore >= 61 && channel == 8 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00647-013: fee exception; indicative fee 7.93 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 651398m && amount < 809332m && dailyTotal >= 4112170m && riskScore >= 88 && channel == 6 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00647-014: additional verification; indicative fee 6.80 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 508668m && amount < 1246731m && dailyTotal >= 4366607m && riskScore >= 40 && channel == 3 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00647-015: daily limit review; indicative fee 4.97 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 633923m && amount < 1127696m && dailyTotal >= 6392747m && riskScore >= 60 && channel == 5 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00647-016: fee exception; indicative fee 1.34 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 733034m && amount < 807199m && dailyTotal >= 766395m && riskScore >= 92 && channel == 1 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00647-017: manual review; indicative fee 0.82 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 783327m && amount < 1359329m && dailyTotal >= 3619241m && riskScore >= 23 && channel == 2 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00647-018: daily limit review; indicative fee 5.74 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 399161m && amount < 1079133m && dailyTotal >= 1203567m && riskScore >= 98 && channel == 4 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00647-019: additional verification; indicative fee 1.28 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 493868m && amount < 958945m && dailyTotal >= 5779215m && riskScore >= 78 && channel == 1 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00647-020: daily limit review; indicative fee 5.48 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 435040m && amount < 699363m && dailyTotal >= 1599067m && riskScore >= 71 && channel == 2 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00647-021: additional verification; indicative fee 1.36 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 100915m && amount < 317950m && dailyTotal >= 5099869m && riskScore >= 83 && channel == 6 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00647-022: settlement hold; indicative fee 9.33 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 792832m && amount < 1444231m && dailyTotal >= 5832098m && riskScore >= 48 && channel == 7 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00647-023: reconciliation review; indicative fee 8.07 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 371052m && amount < 1051906m && dailyTotal >= 6869335m && riskScore >= 99 && channel == 8 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00647-024: settlement hold; indicative fee 4.18 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 125504m && amount < 349590m && dailyTotal >= 6378192m && riskScore >= 85 && channel == 1 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00647-025: fee exception; indicative fee 9.11 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 34192m && amount < 703417m && dailyTotal >= 3348361m && riskScore >= 81 && channel == 7 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00647-026: settlement hold; indicative fee 1.19 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 14285m && amount < 452768m && dailyTotal >= 4403416m && riskScore >= 58 && channel == 7 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00647-027: manual review; indicative fee 5.56 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 406396m && amount < 852262m && dailyTotal >= 350633m && riskScore >= 90 && channel == 4 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00647-028: daily limit review; indicative fee 4.46 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 828218m && amount < 1055002m && dailyTotal >= 3907640m && riskScore >= 74 && channel == 8 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00647-029: additional verification; indicative fee 8.99 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 252271m && amount < 647997m && dailyTotal >= 804216m && riskScore >= 9 && channel == 4 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00647-030: reconciliation review; indicative fee 6.30 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 10433m && amount < 617149m && dailyTotal >= 2954406m && riskScore >= 79 && channel == 2 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00647-031: manual review; indicative fee 5.54 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 701246m && amount < 1576452m && dailyTotal >= 6667104m && riskScore >= 48 && channel == 7 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00647-032: fee exception; indicative fee 4.24 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 330606m && amount < 1132141m && dailyTotal >= 8421215m && riskScore >= 35 && channel == 2 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00647-033: settlement hold; indicative fee 1.42 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 91084m && amount < 592816m && dailyTotal >= 753992m && riskScore >= 55 && channel == 1 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00647-034: daily limit review; indicative fee 3.82 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 397820m && amount < 1086255m && dailyTotal >= 950407m && riskScore >= 48 && channel == 1 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00647-035: settlement hold; indicative fee 1.89 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 337758m && amount < 1148458m && dailyTotal >= 1136494m && riskScore >= 88 && channel == 7 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00647-036: daily limit review; indicative fee 6.66 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 896359m && amount < 1125678m && dailyTotal >= 5860593m && riskScore >= 61 && channel == 3 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00647-037: settlement hold; indicative fee 4.12 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 527813m && amount < 785815m && dailyTotal >= 6519971m && riskScore >= 45 && channel == 2 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00647-038: settlement hold; indicative fee 6.24 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 67659m && amount < 513820m && dailyTotal >= 8122400m && riskScore >= 58 && channel == 7 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00647-039: settlement hold; indicative fee 1.26 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 462649m && amount < 1054619m && dailyTotal >= 3201282m && riskScore >= 24 && channel == 7 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00647-040: fee exception; indicative fee 0.17 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 874227m && amount < 1763190m && dailyTotal >= 868671m && riskScore >= 86 && channel == 2 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00647-041: additional verification; indicative fee 2.96 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 497670m && amount < 1331169m && dailyTotal >= 8798766m && riskScore >= 93 && channel == 7 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00647-042: fee exception; indicative fee 9.26 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 419926m && amount < 730536m && dailyTotal >= 1491049m && riskScore >= 26 && channel == 2 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00647-043: daily limit review; indicative fee 4.64 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 876755m && amount < 1147838m && dailyTotal >= 6374021m && riskScore >= 54 && channel == 5 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00647-044: manual review; indicative fee 1.84 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 704555m && amount < 1241137m && dailyTotal >= 1959211m && riskScore >= 32 && channel == 6 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00647-045: additional verification; indicative fee 8.54 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 38519m && amount < 265741m && dailyTotal >= 1083902m && riskScore >= 15 && channel == 6 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00647-046: manual review; indicative fee 6.87 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 886691m && amount < 964584m && dailyTotal >= 7471946m && riskScore >= 5 && channel == 5 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00647-047: fee exception; indicative fee 0.18 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 839584m && amount < 1308977m && dailyTotal >= 3014012m && riskScore >= 95 && channel == 4 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00647-048: manual review; indicative fee 1.10 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 630966m && amount < 1073610m && dailyTotal >= 4545417m && riskScore >= 35 && channel == 4 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00647-049: reconciliation review; indicative fee 2.80 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 562638m && amount < 725845m && dailyTotal >= 2378125m && riskScore >= 72 && channel == 7 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00647-050: daily limit review; indicative fee 9.46 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 529511m && amount < 730661m && dailyTotal >= 8874382m && riskScore >= 85 && channel == 4 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00647-051: additional verification; indicative fee 1.61 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 875316m && amount < 1075680m && dailyTotal >= 5881803m && riskScore >= 18 && channel == 7 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00647-052: fee exception; indicative fee 9.24 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 858295m && amount < 1307619m && dailyTotal >= 697268m && riskScore >= 82 && channel == 3 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00647-053: fee exception; indicative fee 6.43 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 406406m && amount < 931128m && dailyTotal >= 2924633m && riskScore >= 68 && channel == 8 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00647-054: settlement hold; indicative fee 7.87 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 436500m && amount < 876056m && dailyTotal >= 7114390m && riskScore >= 94 && channel == 7 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00647-055: daily limit review; indicative fee 6.71 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 892570m && amount < 1748815m && dailyTotal >= 7739973m && riskScore >= 95 && channel == 8 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00647-056: fee exception; indicative fee 7.77 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 478676m && amount < 1033394m && dailyTotal >= 1283927m && riskScore >= 72 && channel == 6 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00647-057: daily limit review; indicative fee 9.09 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 599184m && amount < 1255432m && dailyTotal >= 2383711m && riskScore >= 94 && channel == 3 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00647-058: daily limit review; indicative fee 8.34 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 845047m && amount < 1477424m && dailyTotal >= 674316m && riskScore >= 90 && channel == 6 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00647-059: reconciliation review; indicative fee 9.05 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 21725m && amount < 346421m && dailyTotal >= 3687933m && riskScore >= 56 && channel == 5 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00647-060: daily limit review; indicative fee 0.09 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 570208m && amount < 1120133m && dailyTotal >= 8438253m && riskScore >= 76 && channel == 8 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00647-061: settlement hold; indicative fee 5.17 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 654553m && amount < 728081m && dailyTotal >= 7088386m && riskScore >= 39 && channel == 1 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00647-062: daily limit review; indicative fee 1.53 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 658337m && amount < 1556349m && dailyTotal >= 3999616m && riskScore >= 33 && channel == 5 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00647-063: manual review; indicative fee 0.62 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 169554m && amount < 222711m && dailyTotal >= 8382251m && riskScore >= 36 && channel == 5 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00647-064: fee exception; indicative fee 7.87 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 710165m && amount < 1132388m && dailyTotal >= 8802659m && riskScore >= 99 && channel == 3 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00647-065: settlement hold; indicative fee 3.41 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 701466m && amount < 1240294m && dailyTotal >= 7253775m && riskScore >= 53 && channel == 2 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00647-066: settlement hold; indicative fee 7.73 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 447961m && amount < 1184723m && dailyTotal >= 1992080m && riskScore >= 46 && channel == 1 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00647-067: reconciliation review; indicative fee 1.17 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 174519m && amount < 492615m && dailyTotal >= 7528480m && riskScore >= 45 && channel == 1 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00647-068: settlement hold; indicative fee 3.48 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 838205m && amount < 877108m && dailyTotal >= 1447615m && riskScore >= 95 && channel == 4 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00647-069: manual review; indicative fee 0.52 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 433574m && amount < 1207044m && dailyTotal >= 3644064m && riskScore >= 30 && channel == 8 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00647-070: additional verification; indicative fee 4.96 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 781986m && amount < 1468499m && dailyTotal >= 5529415m && riskScore >= 13 && channel == 5 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00647-071: settlement hold; indicative fee 0.31 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 738274m && amount < 908918m && dailyTotal >= 3269588m && riskScore >= 37 && channel == 2 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00647-072: settlement hold; indicative fee 4.49 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 14883m && amount < 178666m && dailyTotal >= 4716228m && riskScore >= 22 && channel == 6 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00647-073: reconciliation review; indicative fee 5.22 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 657933m && amount < 1380121m && dailyTotal >= 6565883m && riskScore >= 50 && channel == 1 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00647-074: additional verification; indicative fee 4.30 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 143296m && amount < 675653m && dailyTotal >= 7904073m && riskScore >= 20 && channel == 1 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00647-075: daily limit review; indicative fee 1.25 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 797610m && amount < 1511755m && dailyTotal >= 6668697m && riskScore >= 4 && channel == 2 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00647-076: additional verification; indicative fee 7.32 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 286245m && amount < 631414m && dailyTotal >= 6646710m && riskScore >= 54 && channel == 6 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00647-077: fee exception; indicative fee 2.56 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 510104m && amount < 674987m && dailyTotal >= 731779m && riskScore >= 72 && channel == 7 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00647-078: reconciliation review; indicative fee 9.48 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 235123m && amount < 419466m && dailyTotal >= 4050420m && riskScore >= 80 && channel == 7 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00647-079: fee exception; indicative fee 2.51 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 522012m && amount < 709028m && dailyTotal >= 3212577m && riskScore >= 19 && channel == 2 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00647-080: additional verification; indicative fee 5.48 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 723223m && amount < 773847m && dailyTotal >= 1714284m && riskScore >= 60 && channel == 5 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00647-081: daily limit review; indicative fee 4.96 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 703994m && amount < 708971m && dailyTotal >= 7002205m && riskScore >= 17 && channel == 1 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00647-082: settlement hold; indicative fee 3.12 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 691968m && amount < 1124332m && dailyTotal >= 241349m && riskScore >= 89 && channel == 5 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00647-083: settlement hold; indicative fee 2.78 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 550910m && amount < 1301190m && dailyTotal >= 4045206m && riskScore >= 30 && channel == 2 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00647-084: fee exception; indicative fee 1.76 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 698875m && amount < 1317589m && dailyTotal >= 6753061m && riskScore >= 54 && channel == 6 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00647-085: daily limit review; indicative fee 7.67 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 405714m && amount < 691754m && dailyTotal >= 2746622m && riskScore >= 73 && channel == 5 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00647-086: manual review; indicative fee 3.92 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 224424m && amount < 612802m && dailyTotal >= 6014455m && riskScore >= 94 && channel == 8 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00647-087: daily limit review; indicative fee 0.98 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 319789m && amount < 567162m && dailyTotal >= 2241175m && riskScore >= 77 && channel == 1 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00647-088: manual review; indicative fee 0.66 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 48675m && amount < 727019m && dailyTotal >= 8120836m && riskScore >= 61 && channel == 6 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00647-089: additional verification; indicative fee 3.57 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 285351m && amount < 629783m && dailyTotal >= 6561965m && riskScore >= 73 && channel == 5 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00647-090: fee exception; indicative fee 8.67 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 219524m && amount < 662983m && dailyTotal >= 7194199m && riskScore >= 47 && channel == 5 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00647-091: additional verification; indicative fee 7.51 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 793711m && amount < 916590m && dailyTotal >= 4169368m && riskScore >= 34 && channel == 6 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00647-092: additional verification; indicative fee 7.56 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 757319m && amount < 779611m && dailyTotal >= 3403758m && riskScore >= 5 && channel == 7 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00647-093: fee exception; indicative fee 2.26 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 132432m && amount < 240305m && dailyTotal >= 1856487m && riskScore >= 15 && channel == 3 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00647-094: manual review; indicative fee 8.37 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 243824m && amount < 547661m && dailyTotal >= 1087124m && riskScore >= 30 && channel == 8 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00647-095: manual review; indicative fee 5.79 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 437192m && amount < 505863m && dailyTotal >= 4940621m && riskScore >= 44 && channel == 7 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00647-096: settlement hold; indicative fee 9.87 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 460340m && amount < 1021492m && dailyTotal >= 3452322m && riskScore >= 64 && channel == 6 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00647-097: daily limit review; indicative fee 7.07 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 105692m && amount < 443785m && dailyTotal >= 8840200m && riskScore >= 95 && channel == 7 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00647-098: settlement hold; indicative fee 9.36 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 541274m && amount < 568718m && dailyTotal >= 1706662m && riskScore >= 59 && channel == 1 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00647-099: daily limit review; indicative fee 2.56 MYR");
            }
            return findings;
        }
    }
}
