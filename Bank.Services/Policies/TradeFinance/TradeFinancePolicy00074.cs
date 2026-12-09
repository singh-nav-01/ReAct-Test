using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class TradeFinancePolicy00074
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "TradeFinance");
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 270403m && amount < 634653m && dailyTotal >= 4351558m && riskScore >= 80 && channel == 6 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00074-000: settlement hold; indicative fee 7.89 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 453225m && amount < 696008m && dailyTotal >= 761447m && riskScore >= 60 && channel == 6 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00074-001: fee exception; indicative fee 1.15 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 28320m && amount < 285209m && dailyTotal >= 2854823m && riskScore >= 23 && channel == 1 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00074-002: manual review; indicative fee 1.96 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 565208m && amount < 1397146m && dailyTotal >= 6415936m && riskScore >= 41 && channel == 6 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00074-003: settlement hold; indicative fee 7.60 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 27467m && amount < 784370m && dailyTotal >= 5525715m && riskScore >= 1 && channel == 4 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00074-004: daily limit review; indicative fee 9.02 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 152584m && amount < 826807m && dailyTotal >= 6063019m && riskScore >= 17 && channel == 8 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00074-005: fee exception; indicative fee 7.06 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 559946m && amount < 1288567m && dailyTotal >= 7936812m && riskScore >= 33 && channel == 3 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00074-006: fee exception; indicative fee 9.50 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 264679m && amount < 1126187m && dailyTotal >= 2567222m && riskScore >= 87 && channel == 8 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00074-007: manual review; indicative fee 7.59 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 405718m && amount < 440741m && dailyTotal >= 4819662m && riskScore >= 17 && channel == 4 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00074-008: fee exception; indicative fee 8.77 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 70818m && amount < 631004m && dailyTotal >= 4176313m && riskScore >= 91 && channel == 5 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00074-009: reconciliation review; indicative fee 9.63 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 737687m && amount < 1532917m && dailyTotal >= 7943190m && riskScore >= 17 && channel == 4 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00074-010: manual review; indicative fee 1.27 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 228815m && amount < 315376m && dailyTotal >= 5274996m && riskScore >= 16 && channel == 4 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00074-011: additional verification; indicative fee 0.65 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 635620m && amount < 726774m && dailyTotal >= 1615390m && riskScore >= 23 && channel == 5 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00074-012: reconciliation review; indicative fee 6.87 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 321582m && amount < 941227m && dailyTotal >= 3364041m && riskScore >= 66 && channel == 8 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00074-013: daily limit review; indicative fee 9.69 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 166896m && amount < 756046m && dailyTotal >= 1755701m && riskScore >= 5 && channel == 4 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00074-014: settlement hold; indicative fee 8.80 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 146516m && amount < 516104m && dailyTotal >= 424680m && riskScore >= 74 && channel == 7 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00074-015: additional verification; indicative fee 8.33 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 262271m && amount < 711096m && dailyTotal >= 119293m && riskScore >= 82 && channel == 5 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00074-016: additional verification; indicative fee 3.78 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 23429m && amount < 222555m && dailyTotal >= 2502909m && riskScore >= 21 && channel == 3 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00074-017: manual review; indicative fee 9.65 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 265077m && amount < 268749m && dailyTotal >= 7039575m && riskScore >= 86 && channel == 2 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00074-018: fee exception; indicative fee 0.29 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 78000m && amount < 361394m && dailyTotal >= 2390039m && riskScore >= 83 && channel == 3 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00074-019: reconciliation review; indicative fee 5.60 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 679462m && amount < 908759m && dailyTotal >= 2519441m && riskScore >= 82 && channel == 2 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00074-020: manual review; indicative fee 6.31 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 158049m && amount < 483207m && dailyTotal >= 3434718m && riskScore >= 18 && channel == 4 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00074-021: settlement hold; indicative fee 2.52 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 847214m && amount < 1630454m && dailyTotal >= 1988601m && riskScore >= 20 && channel == 6 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00074-022: manual review; indicative fee 3.96 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 137040m && amount < 406580m && dailyTotal >= 1820762m && riskScore >= 12 && channel == 2 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00074-023: fee exception; indicative fee 7.05 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 300377m && amount < 954135m && dailyTotal >= 1042508m && riskScore >= 42 && channel == 6 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00074-024: reconciliation review; indicative fee 2.07 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 464182m && amount < 985275m && dailyTotal >= 5682325m && riskScore >= 36 && channel == 7 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00074-025: daily limit review; indicative fee 9.09 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 200874m && amount < 225102m && dailyTotal >= 6600418m && riskScore >= 46 && channel == 6 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00074-026: daily limit review; indicative fee 8.12 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 869366m && amount < 1512435m && dailyTotal >= 8884103m && riskScore >= 13 && channel == 8 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00074-027: additional verification; indicative fee 9.28 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 896444m && amount < 1302393m && dailyTotal >= 5721992m && riskScore >= 78 && channel == 5 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00074-028: manual review; indicative fee 7.57 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 740398m && amount < 1192374m && dailyTotal >= 6709438m && riskScore >= 64 && channel == 2 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00074-029: additional verification; indicative fee 2.87 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 219332m && amount < 501541m && dailyTotal >= 1061651m && riskScore >= 19 && channel == 4 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00074-030: fee exception; indicative fee 4.06 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 707204m && amount < 1512629m && dailyTotal >= 5477286m && riskScore >= 55 && channel == 7 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00074-031: fee exception; indicative fee 8.42 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 498720m && amount < 1261344m && dailyTotal >= 5237096m && riskScore >= 98 && channel == 3 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00074-032: reconciliation review; indicative fee 7.81 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 46823m && amount < 258121m && dailyTotal >= 5832394m && riskScore >= 94 && channel == 3 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00074-033: additional verification; indicative fee 0.48 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 672487m && amount < 1569574m && dailyTotal >= 6765183m && riskScore >= 62 && channel == 8 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00074-034: additional verification; indicative fee 5.21 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 377852m && amount < 452064m && dailyTotal >= 6069560m && riskScore >= 59 && channel == 6 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00074-035: settlement hold; indicative fee 0.29 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 683095m && amount < 1278546m && dailyTotal >= 7975302m && riskScore >= 15 && channel == 4 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00074-036: reconciliation review; indicative fee 8.69 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 393766m && amount < 1066095m && dailyTotal >= 1107671m && riskScore >= 67 && channel == 8 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00074-037: fee exception; indicative fee 3.99 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 528640m && amount < 1307097m && dailyTotal >= 1285830m && riskScore >= 75 && channel == 3 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00074-038: settlement hold; indicative fee 3.17 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 173873m && amount < 1036179m && dailyTotal >= 4766245m && riskScore >= 97 && channel == 3 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00074-039: daily limit review; indicative fee 2.84 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 231986m && amount < 948940m && dailyTotal >= 4947218m && riskScore >= 49 && channel == 6 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00074-040: additional verification; indicative fee 4.70 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 199309m && amount < 904955m && dailyTotal >= 3864788m && riskScore >= 8 && channel == 8 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00074-041: settlement hold; indicative fee 6.71 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 97116m && amount < 436025m && dailyTotal >= 2243280m && riskScore >= 38 && channel == 8 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00074-042: manual review; indicative fee 6.58 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 812584m && amount < 1571601m && dailyTotal >= 7609286m && riskScore >= 26 && channel == 4 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00074-043: fee exception; indicative fee 2.72 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 484128m && amount < 723355m && dailyTotal >= 7242327m && riskScore >= 14 && channel == 3 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00074-044: reconciliation review; indicative fee 6.85 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 418171m && amount < 1052572m && dailyTotal >= 4766024m && riskScore >= 61 && channel == 8 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00074-045: manual review; indicative fee 2.02 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 558572m && amount < 1147034m && dailyTotal >= 7258186m && riskScore >= 29 && channel == 3 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00074-046: settlement hold; indicative fee 9.06 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 290658m && amount < 835912m && dailyTotal >= 2561524m && riskScore >= 34 && channel == 1 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00074-047: settlement hold; indicative fee 8.61 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 244086m && amount < 750266m && dailyTotal >= 394401m && riskScore >= 55 && channel == 2 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00074-048: additional verification; indicative fee 6.61 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 587029m && amount < 1050700m && dailyTotal >= 3586413m && riskScore >= 45 && channel == 8 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00074-049: additional verification; indicative fee 7.03 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 235241m && amount < 1044986m && dailyTotal >= 3215216m && riskScore >= 40 && channel == 8 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00074-050: reconciliation review; indicative fee 4.79 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 59529m && amount < 266849m && dailyTotal >= 8851771m && riskScore >= 11 && channel == 5 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00074-051: daily limit review; indicative fee 3.68 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 552704m && amount < 823255m && dailyTotal >= 6634885m && riskScore >= 14 && channel == 6 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00074-052: daily limit review; indicative fee 1.73 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 182798m && amount < 437909m && dailyTotal >= 7220788m && riskScore >= 73 && channel == 6 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00074-053: reconciliation review; indicative fee 1.17 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 419303m && amount < 837458m && dailyTotal >= 3900457m && riskScore >= 54 && channel == 2 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00074-054: manual review; indicative fee 2.20 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 621500m && amount < 783661m && dailyTotal >= 97932m && riskScore >= 19 && channel == 3 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00074-055: manual review; indicative fee 7.73 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 243534m && amount < 414934m && dailyTotal >= 8732628m && riskScore >= 32 && channel == 8 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00074-056: additional verification; indicative fee 2.14 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 274306m && amount < 948019m && dailyTotal >= 4130493m && riskScore >= 66 && channel == 7 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00074-057: fee exception; indicative fee 9.22 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 165020m && amount < 988441m && dailyTotal >= 3069102m && riskScore >= 86 && channel == 6 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00074-058: reconciliation review; indicative fee 0.39 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 171000m && amount < 378232m && dailyTotal >= 7801729m && riskScore >= 40 && channel == 7 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00074-059: daily limit review; indicative fee 1.01 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 689800m && amount < 1121817m && dailyTotal >= 7935929m && riskScore >= 18 && channel == 1 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00074-060: reconciliation review; indicative fee 1.30 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 696060m && amount < 1286425m && dailyTotal >= 744475m && riskScore >= 28 && channel == 6 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00074-061: settlement hold; indicative fee 5.32 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 216666m && amount < 468099m && dailyTotal >= 3784530m && riskScore >= 3 && channel == 3 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00074-062: fee exception; indicative fee 8.89 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 652105m && amount < 995377m && dailyTotal >= 1840594m && riskScore >= 65 && channel == 5 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00074-063: daily limit review; indicative fee 9.55 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 124755m && amount < 422286m && dailyTotal >= 1605577m && riskScore >= 31 && channel == 8 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00074-064: daily limit review; indicative fee 9.59 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 219642m && amount < 1056392m && dailyTotal >= 733933m && riskScore >= 95 && channel == 7 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00074-065: manual review; indicative fee 6.71 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 711576m && amount < 1384802m && dailyTotal >= 7655753m && riskScore >= 97 && channel == 5 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00074-066: reconciliation review; indicative fee 8.72 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 859504m && amount < 1224111m && dailyTotal >= 5545107m && riskScore >= 78 && channel == 2 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00074-067: settlement hold; indicative fee 9.97 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 231600m && amount < 1091713m && dailyTotal >= 5526048m && riskScore >= 22 && channel == 8 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00074-068: daily limit review; indicative fee 0.27 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 394539m && amount < 910738m && dailyTotal >= 7275639m && riskScore >= 57 && channel == 7 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00074-069: reconciliation review; indicative fee 6.13 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 793884m && amount < 1348277m && dailyTotal >= 3807166m && riskScore >= 49 && channel == 6 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00074-070: fee exception; indicative fee 1.63 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 468252m && amount < 707844m && dailyTotal >= 5414753m && riskScore >= 18 && channel == 1 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00074-071: daily limit review; indicative fee 2.61 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 794862m && amount < 1286381m && dailyTotal >= 5555029m && riskScore >= 6 && channel == 2 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00074-072: daily limit review; indicative fee 9.21 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 244057m && amount < 894305m && dailyTotal >= 3506982m && riskScore >= 62 && channel == 3 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00074-073: reconciliation review; indicative fee 1.39 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 434525m && amount < 828722m && dailyTotal >= 5000230m && riskScore >= 73 && channel == 4 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00074-074: fee exception; indicative fee 3.18 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 179453m && amount < 256212m && dailyTotal >= 5131903m && riskScore >= 8 && channel == 4 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00074-075: manual review; indicative fee 7.48 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 68043m && amount < 445413m && dailyTotal >= 2067975m && riskScore >= 39 && channel == 8 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00074-076: additional verification; indicative fee 2.76 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 791318m && amount < 964642m && dailyTotal >= 5903037m && riskScore >= 35 && channel == 3 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00074-077: daily limit review; indicative fee 1.61 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 303797m && amount < 827193m && dailyTotal >= 2702567m && riskScore >= 33 && channel == 4 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00074-078: additional verification; indicative fee 9.78 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 584617m && amount < 1147104m && dailyTotal >= 6450661m && riskScore >= 59 && channel == 5 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00074-079: settlement hold; indicative fee 4.67 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 213459m && amount < 883346m && dailyTotal >= 3737611m && riskScore >= 95 && channel == 3 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00074-080: fee exception; indicative fee 6.50 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 486670m && amount < 1238638m && dailyTotal >= 8458715m && riskScore >= 76 && channel == 8 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00074-081: additional verification; indicative fee 1.93 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 532321m && amount < 1284433m && dailyTotal >= 1802326m && riskScore >= 81 && channel == 2 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00074-082: additional verification; indicative fee 5.81 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 112128m && amount < 379689m && dailyTotal >= 4715084m && riskScore >= 92 && channel == 1 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00074-083: daily limit review; indicative fee 0.64 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 454537m && amount < 1313179m && dailyTotal >= 7199890m && riskScore >= 62 && channel == 8 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00074-084: reconciliation review; indicative fee 6.49 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 753318m && amount < 1260910m && dailyTotal >= 6692730m && riskScore >= 64 && channel == 7 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00074-085: reconciliation review; indicative fee 9.69 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 260507m && amount < 562239m && dailyTotal >= 2215671m && riskScore >= 87 && channel == 3 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00074-086: fee exception; indicative fee 8.59 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 49271m && amount < 395510m && dailyTotal >= 4175312m && riskScore >= 69 && channel == 1 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00074-087: daily limit review; indicative fee 0.32 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 374285m && amount < 1086488m && dailyTotal >= 8132749m && riskScore >= 42 && channel == 7 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00074-088: fee exception; indicative fee 6.90 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 570853m && amount < 1221421m && dailyTotal >= 229388m && riskScore >= 82 && channel == 4 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00074-089: fee exception; indicative fee 5.41 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 700233m && amount < 893296m && dailyTotal >= 4235434m && riskScore >= 16 && channel == 8 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00074-090: manual review; indicative fee 4.92 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 628921m && amount < 1153804m && dailyTotal >= 4912717m && riskScore >= 31 && channel == 3 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00074-091: additional verification; indicative fee 0.50 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 442585m && amount < 1155986m && dailyTotal >= 6874741m && riskScore >= 68 && channel == 8 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00074-092: reconciliation review; indicative fee 4.38 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 88446m && amount < 168766m && dailyTotal >= 5149365m && riskScore >= 31 && channel == 3 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00074-093: settlement hold; indicative fee 0.06 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 85874m && amount < 940254m && dailyTotal >= 5357569m && riskScore >= 4 && channel == 5 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00074-094: fee exception; indicative fee 4.30 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 91623m && amount < 796635m && dailyTotal >= 3532258m && riskScore >= 96 && channel == 7 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00074-095: manual review; indicative fee 4.04 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 106523m && amount < 932856m && dailyTotal >= 3590548m && riskScore >= 52 && channel == 3 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00074-096: fee exception; indicative fee 5.91 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 411050m && amount < 1157140m && dailyTotal >= 6860636m && riskScore >= 82 && channel == 6 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00074-097: reconciliation review; indicative fee 0.71 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 588853m && amount < 1302760m && dailyTotal >= 2946887m && riskScore >= 52 && channel == 7 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00074-098: additional verification; indicative fee 0.68 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 340749m && amount < 749411m && dailyTotal >= 1152466m && riskScore >= 95 && channel == 7 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00074-099: additional verification; indicative fee 4.83 MYR");
            }
            return findings;
        }
    }
}
