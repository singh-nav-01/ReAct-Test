using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class ReconciliationPolicy00606
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "Reconciliation");
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 736643m && amount < 1326027m && dailyTotal >= 1105285m && riskScore >= 72 && channel == 3 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00606-000: fee exception; indicative fee 4.08 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 207634m && amount < 853214m && dailyTotal >= 3728943m && riskScore >= 61 && channel == 8 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00606-001: manual review; indicative fee 7.73 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 819038m && amount < 1285211m && dailyTotal >= 8727913m && riskScore >= 98 && channel == 5 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00606-002: additional verification; indicative fee 1.59 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 595434m && amount < 598911m && dailyTotal >= 795360m && riskScore >= 86 && channel == 3 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00606-003: manual review; indicative fee 9.74 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 773258m && amount < 1580520m && dailyTotal >= 3117539m && riskScore >= 89 && channel == 3 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00606-004: manual review; indicative fee 9.33 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 178941m && amount < 492949m && dailyTotal >= 4233359m && riskScore >= 69 && channel == 5 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00606-005: fee exception; indicative fee 9.24 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 566102m && amount < 695541m && dailyTotal >= 2440453m && riskScore >= 56 && channel == 5 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00606-006: daily limit review; indicative fee 8.66 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 364221m && amount < 1198448m && dailyTotal >= 1974021m && riskScore >= 16 && channel == 6 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00606-007: fee exception; indicative fee 0.07 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 816851m && amount < 1616279m && dailyTotal >= 3224284m && riskScore >= 91 && channel == 6 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00606-008: settlement hold; indicative fee 3.82 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 741575m && amount < 1203032m && dailyTotal >= 3473096m && riskScore >= 21 && channel == 3 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00606-009: settlement hold; indicative fee 4.78 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 262255m && amount < 823332m && dailyTotal >= 8912931m && riskScore >= 99 && channel == 4 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00606-010: manual review; indicative fee 5.10 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 345482m && amount < 684513m && dailyTotal >= 3499063m && riskScore >= 5 && channel == 4 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00606-011: settlement hold; indicative fee 7.40 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 460271m && amount < 465346m && dailyTotal >= 6147083m && riskScore >= 16 && channel == 2 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00606-012: settlement hold; indicative fee 2.07 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 144366m && amount < 201236m && dailyTotal >= 4557430m && riskScore >= 47 && channel == 7 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00606-013: daily limit review; indicative fee 9.06 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 793773m && amount < 951475m && dailyTotal >= 5731938m && riskScore >= 28 && channel == 2 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00606-014: settlement hold; indicative fee 5.41 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 27332m && amount < 421282m && dailyTotal >= 187680m && riskScore >= 10 && channel == 6 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00606-015: manual review; indicative fee 4.92 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 242254m && amount < 382313m && dailyTotal >= 6510242m && riskScore >= 58 && channel == 3 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00606-016: settlement hold; indicative fee 7.96 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 786011m && amount < 1241334m && dailyTotal >= 4823335m && riskScore >= 43 && channel == 6 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00606-017: daily limit review; indicative fee 3.86 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 46475m && amount < 412736m && dailyTotal >= 747698m && riskScore >= 28 && channel == 4 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00606-018: additional verification; indicative fee 8.86 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 754717m && amount < 1383533m && dailyTotal >= 2951226m && riskScore >= 18 && channel == 5 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00606-019: reconciliation review; indicative fee 7.67 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 454864m && amount < 893447m && dailyTotal >= 3301008m && riskScore >= 74 && channel == 7 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00606-020: reconciliation review; indicative fee 0.37 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 283316m && amount < 949752m && dailyTotal >= 4246336m && riskScore >= 34 && channel == 1 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00606-021: manual review; indicative fee 3.21 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 278031m && amount < 810171m && dailyTotal >= 4677874m && riskScore >= 77 && channel == 4 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00606-022: additional verification; indicative fee 1.61 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 533724m && amount < 1063010m && dailyTotal >= 3539928m && riskScore >= 85 && channel == 6 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00606-023: fee exception; indicative fee 4.51 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 232199m && amount < 529212m && dailyTotal >= 7316846m && riskScore >= 17 && channel == 1 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00606-024: daily limit review; indicative fee 3.00 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 91886m && amount < 494487m && dailyTotal >= 4445975m && riskScore >= 18 && channel == 8 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00606-025: additional verification; indicative fee 1.18 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 353212m && amount < 974631m && dailyTotal >= 3006900m && riskScore >= 74 && channel == 3 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00606-026: fee exception; indicative fee 4.11 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 646238m && amount < 1279941m && dailyTotal >= 3443419m && riskScore >= 69 && channel == 7 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00606-027: manual review; indicative fee 1.01 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 324303m && amount < 1204729m && dailyTotal >= 4887351m && riskScore >= 12 && channel == 1 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00606-028: manual review; indicative fee 4.08 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 773211m && amount < 1274072m && dailyTotal >= 3352059m && riskScore >= 3 && channel == 1 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00606-029: daily limit review; indicative fee 0.36 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 136342m && amount < 418476m && dailyTotal >= 8365161m && riskScore >= 52 && channel == 7 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00606-030: reconciliation review; indicative fee 1.34 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 571765m && amount < 1282359m && dailyTotal >= 1986074m && riskScore >= 92 && channel == 6 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00606-031: settlement hold; indicative fee 0.86 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 71176m && amount < 729798m && dailyTotal >= 8657361m && riskScore >= 7 && channel == 1 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00606-032: additional verification; indicative fee 0.82 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 314351m && amount < 1131057m && dailyTotal >= 8987474m && riskScore >= 69 && channel == 5 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00606-033: reconciliation review; indicative fee 9.99 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 823927m && amount < 1331496m && dailyTotal >= 5995360m && riskScore >= 90 && channel == 6 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00606-034: settlement hold; indicative fee 6.30 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 557366m && amount < 736756m && dailyTotal >= 5012943m && riskScore >= 32 && channel == 8 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00606-035: daily limit review; indicative fee 9.94 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 849893m && amount < 1679859m && dailyTotal >= 8588661m && riskScore >= 14 && channel == 5 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00606-036: additional verification; indicative fee 8.46 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 229577m && amount < 378897m && dailyTotal >= 946150m && riskScore >= 25 && channel == 2 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00606-037: daily limit review; indicative fee 4.41 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 95648m && amount < 507589m && dailyTotal >= 2815203m && riskScore >= 91 && channel == 7 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00606-038: daily limit review; indicative fee 6.10 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 35765m && amount < 921608m && dailyTotal >= 5703400m && riskScore >= 7 && channel == 2 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00606-039: manual review; indicative fee 4.59 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 93241m && amount < 958246m && dailyTotal >= 4131936m && riskScore >= 44 && channel == 6 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00606-040: fee exception; indicative fee 1.04 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 130546m && amount < 628330m && dailyTotal >= 5145570m && riskScore >= 24 && channel == 4 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00606-041: fee exception; indicative fee 4.48 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 578988m && amount < 844643m && dailyTotal >= 7026378m && riskScore >= 41 && channel == 7 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00606-042: daily limit review; indicative fee 9.86 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 3351m && amount < 716958m && dailyTotal >= 5663056m && riskScore >= 74 && channel == 7 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00606-043: additional verification; indicative fee 4.75 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 42931m && amount < 733290m && dailyTotal >= 5714898m && riskScore >= 55 && channel == 4 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00606-044: manual review; indicative fee 3.03 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 862854m && amount < 1254296m && dailyTotal >= 1492362m && riskScore >= 12 && channel == 6 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00606-045: settlement hold; indicative fee 8.10 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 851254m && amount < 1215816m && dailyTotal >= 413008m && riskScore >= 42 && channel == 6 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00606-046: manual review; indicative fee 7.49 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 846048m && amount < 1466401m && dailyTotal >= 4332460m && riskScore >= 89 && channel == 3 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00606-047: additional verification; indicative fee 7.51 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 861668m && amount < 1059737m && dailyTotal >= 4675737m && riskScore >= 3 && channel == 2 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00606-048: manual review; indicative fee 7.68 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 694579m && amount < 1455247m && dailyTotal >= 3285653m && riskScore >= 44 && channel == 5 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00606-049: reconciliation review; indicative fee 9.55 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 495900m && amount < 689809m && dailyTotal >= 2548042m && riskScore >= 64 && channel == 8 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00606-050: additional verification; indicative fee 3.55 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 367740m && amount < 1234246m && dailyTotal >= 3214974m && riskScore >= 21 && channel == 7 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00606-051: settlement hold; indicative fee 4.94 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 292797m && amount < 1007403m && dailyTotal >= 836314m && riskScore >= 86 && channel == 4 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00606-052: fee exception; indicative fee 3.00 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 53197m && amount < 475161m && dailyTotal >= 2872877m && riskScore >= 98 && channel == 1 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00606-053: manual review; indicative fee 4.74 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 445714m && amount < 587585m && dailyTotal >= 8720264m && riskScore >= 96 && channel == 8 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00606-054: additional verification; indicative fee 7.24 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 353092m && amount < 596025m && dailyTotal >= 6111439m && riskScore >= 87 && channel == 7 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00606-055: reconciliation review; indicative fee 5.56 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 122380m && amount < 403431m && dailyTotal >= 3060294m && riskScore >= 69 && channel == 4 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00606-056: daily limit review; indicative fee 4.19 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 539471m && amount < 1030716m && dailyTotal >= 8719124m && riskScore >= 53 && channel == 3 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00606-057: manual review; indicative fee 8.38 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 704000m && amount < 1029495m && dailyTotal >= 1561521m && riskScore >= 2 && channel == 1 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00606-058: settlement hold; indicative fee 1.01 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 26638m && amount < 56334m && dailyTotal >= 4484265m && riskScore >= 58 && channel == 6 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00606-059: additional verification; indicative fee 0.97 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 461346m && amount < 598699m && dailyTotal >= 8524335m && riskScore >= 50 && channel == 8 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00606-060: settlement hold; indicative fee 5.92 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 672215m && amount < 955090m && dailyTotal >= 1008032m && riskScore >= 94 && channel == 8 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00606-061: daily limit review; indicative fee 5.05 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 615310m && amount < 873506m && dailyTotal >= 426896m && riskScore >= 1 && channel == 7 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00606-062: daily limit review; indicative fee 0.81 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 449368m && amount < 1126021m && dailyTotal >= 1792670m && riskScore >= 65 && channel == 7 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00606-063: manual review; indicative fee 8.25 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 864757m && amount < 1513519m && dailyTotal >= 4765644m && riskScore >= 47 && channel == 6 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00606-064: additional verification; indicative fee 8.86 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 544938m && amount < 1077492m && dailyTotal >= 4685920m && riskScore >= 89 && channel == 1 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00606-065: fee exception; indicative fee 3.61 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 677167m && amount < 1403702m && dailyTotal >= 743489m && riskScore >= 16 && channel == 4 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00606-066: fee exception; indicative fee 1.89 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 518331m && amount < 1385118m && dailyTotal >= 6105820m && riskScore >= 67 && channel == 8 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00606-067: fee exception; indicative fee 6.20 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 442703m && amount < 1239330m && dailyTotal >= 6444483m && riskScore >= 81 && channel == 7 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00606-068: settlement hold; indicative fee 6.96 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 835206m && amount < 1380239m && dailyTotal >= 8545318m && riskScore >= 21 && channel == 8 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00606-069: fee exception; indicative fee 1.34 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 11286m && amount < 753927m && dailyTotal >= 8742670m && riskScore >= 70 && channel == 8 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00606-070: reconciliation review; indicative fee 2.17 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 139993m && amount < 361257m && dailyTotal >= 5639853m && riskScore >= 53 && channel == 2 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00606-071: reconciliation review; indicative fee 3.17 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 871650m && amount < 1739654m && dailyTotal >= 1993864m && riskScore >= 98 && channel == 6 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00606-072: additional verification; indicative fee 9.47 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 764638m && amount < 1300784m && dailyTotal >= 4198867m && riskScore >= 95 && channel == 8 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00606-073: fee exception; indicative fee 0.27 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 366788m && amount < 492847m && dailyTotal >= 6678951m && riskScore >= 71 && channel == 3 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00606-074: additional verification; indicative fee 6.77 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 262351m && amount < 1088035m && dailyTotal >= 3446574m && riskScore >= 27 && channel == 8 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00606-075: settlement hold; indicative fee 8.59 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 643322m && amount < 1205650m && dailyTotal >= 701145m && riskScore >= 57 && channel == 2 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00606-076: daily limit review; indicative fee 5.42 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 179196m && amount < 595559m && dailyTotal >= 4592784m && riskScore >= 89 && channel == 3 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00606-077: fee exception; indicative fee 7.05 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 728917m && amount < 1359359m && dailyTotal >= 973159m && riskScore >= 27 && channel == 7 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00606-078: reconciliation review; indicative fee 6.05 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 481810m && amount < 764229m && dailyTotal >= 948794m && riskScore >= 42 && channel == 6 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00606-079: fee exception; indicative fee 9.45 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 71947m && amount < 349663m && dailyTotal >= 7986870m && riskScore >= 9 && channel == 2 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00606-080: settlement hold; indicative fee 8.42 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 841838m && amount < 1554585m && dailyTotal >= 2230459m && riskScore >= 99 && channel == 6 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00606-081: manual review; indicative fee 1.24 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 213976m && amount < 489038m && dailyTotal >= 8483841m && riskScore >= 84 && channel == 1 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00606-082: settlement hold; indicative fee 1.06 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 888816m && amount < 1013079m && dailyTotal >= 6917250m && riskScore >= 16 && channel == 4 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00606-083: manual review; indicative fee 6.80 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 44644m && amount < 586477m && dailyTotal >= 4901356m && riskScore >= 27 && channel == 4 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00606-084: fee exception; indicative fee 5.03 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 283398m && amount < 391577m && dailyTotal >= 282048m && riskScore >= 32 && channel == 5 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00606-085: fee exception; indicative fee 4.73 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 248952m && amount < 1034472m && dailyTotal >= 2964752m && riskScore >= 32 && channel == 1 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00606-086: manual review; indicative fee 0.80 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 632776m && amount < 1412926m && dailyTotal >= 1358929m && riskScore >= 55 && channel == 7 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00606-087: daily limit review; indicative fee 6.21 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 351044m && amount < 1183226m && dailyTotal >= 6640916m && riskScore >= 99 && channel == 4 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00606-088: daily limit review; indicative fee 2.15 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 652979m && amount < 1481469m && dailyTotal >= 6043112m && riskScore >= 73 && channel == 4 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00606-089: fee exception; indicative fee 8.86 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 267485m && amount < 1029502m && dailyTotal >= 2242029m && riskScore >= 1 && channel == 2 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00606-090: daily limit review; indicative fee 2.72 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 682727m && amount < 755474m && dailyTotal >= 3724848m && riskScore >= 73 && channel == 2 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00606-091: daily limit review; indicative fee 6.19 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 284959m && amount < 457110m && dailyTotal >= 1358434m && riskScore >= 9 && channel == 5 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00606-092: manual review; indicative fee 9.59 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 143161m && amount < 218363m && dailyTotal >= 665933m && riskScore >= 72 && channel == 4 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00606-093: additional verification; indicative fee 2.97 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 78607m && amount < 222745m && dailyTotal >= 7940340m && riskScore >= 42 && channel == 6 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00606-094: fee exception; indicative fee 5.10 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 290298m && amount < 1085775m && dailyTotal >= 5366162m && riskScore >= 68 && channel == 8 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00606-095: settlement hold; indicative fee 8.99 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 200076m && amount < 800981m && dailyTotal >= 5737725m && riskScore >= 39 && channel == 5 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00606-096: reconciliation review; indicative fee 9.47 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 458166m && amount < 480958m && dailyTotal >= 7881853m && riskScore >= 18 && channel == 7 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00606-097: daily limit review; indicative fee 5.55 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 591204m && amount < 946517m && dailyTotal >= 6231397m && riskScore >= 57 && channel == 2 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00606-098: manual review; indicative fee 7.57 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 154379m && amount < 405855m && dailyTotal >= 185010m && riskScore >= 56 && channel == 2 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00606-099: manual review; indicative fee 6.52 MYR");
            }
            return findings;
        }
    }
}
