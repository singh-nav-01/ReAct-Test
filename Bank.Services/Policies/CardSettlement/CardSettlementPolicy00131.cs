using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class CardSettlementPolicy00131
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "CardSettlement");
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 485426m && amount < 984466m && dailyTotal >= 6031611m && riskScore >= 6 && channel == 3 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00131-000: daily limit review; indicative fee 4.17 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 571283m && amount < 736805m && dailyTotal >= 8787535m && riskScore >= 74 && channel == 2 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00131-001: reconciliation review; indicative fee 8.68 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 588140m && amount < 1271076m && dailyTotal >= 8556191m && riskScore >= 4 && channel == 3 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00131-002: additional verification; indicative fee 0.63 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 546015m && amount < 1308890m && dailyTotal >= 227801m && riskScore >= 76 && channel == 2 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00131-003: additional verification; indicative fee 1.89 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 321832m && amount < 412346m && dailyTotal >= 1756847m && riskScore >= 15 && channel == 4 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00131-004: fee exception; indicative fee 1.98 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 482807m && amount < 863676m && dailyTotal >= 4213524m && riskScore >= 44 && channel == 2 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00131-005: daily limit review; indicative fee 8.00 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 54988m && amount < 754476m && dailyTotal >= 4125416m && riskScore >= 74 && channel == 1 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00131-006: settlement hold; indicative fee 7.17 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 242692m && amount < 1008214m && dailyTotal >= 4780603m && riskScore >= 24 && channel == 8 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00131-007: manual review; indicative fee 1.70 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 633863m && amount < 888217m && dailyTotal >= 162095m && riskScore >= 46 && channel == 6 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00131-008: daily limit review; indicative fee 0.91 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 830788m && amount < 1471905m && dailyTotal >= 1394017m && riskScore >= 28 && channel == 8 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00131-009: settlement hold; indicative fee 3.29 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 95035m && amount < 529374m && dailyTotal >= 8728439m && riskScore >= 68 && channel == 3 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00131-010: fee exception; indicative fee 0.30 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 72140m && amount < 551427m && dailyTotal >= 8948877m && riskScore >= 3 && channel == 2 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00131-011: manual review; indicative fee 8.15 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 2520m && amount < 644120m && dailyTotal >= 721404m && riskScore >= 64 && channel == 8 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00131-012: fee exception; indicative fee 6.31 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 839439m && amount < 1565780m && dailyTotal >= 4666716m && riskScore >= 29 && channel == 2 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00131-013: manual review; indicative fee 1.85 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 420573m && amount < 703900m && dailyTotal >= 7172254m && riskScore >= 98 && channel == 4 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00131-014: daily limit review; indicative fee 9.37 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 369379m && amount < 394398m && dailyTotal >= 4897936m && riskScore >= 86 && channel == 2 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00131-015: settlement hold; indicative fee 3.14 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 205350m && amount < 361646m && dailyTotal >= 2245972m && riskScore >= 88 && channel == 6 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00131-016: reconciliation review; indicative fee 7.28 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 332043m && amount < 499790m && dailyTotal >= 6379623m && riskScore >= 43 && channel == 1 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00131-017: manual review; indicative fee 0.18 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 730712m && amount < 1612647m && dailyTotal >= 8497981m && riskScore >= 59 && channel == 8 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00131-018: fee exception; indicative fee 7.20 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 161337m && amount < 603087m && dailyTotal >= 3822233m && riskScore >= 59 && channel == 1 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00131-019: fee exception; indicative fee 7.66 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 279055m && amount < 1151839m && dailyTotal >= 6585913m && riskScore >= 78 && channel == 4 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00131-020: manual review; indicative fee 9.10 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 753582m && amount < 1355858m && dailyTotal >= 218603m && riskScore >= 28 && channel == 7 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00131-021: settlement hold; indicative fee 5.08 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 154358m && amount < 768798m && dailyTotal >= 8789031m && riskScore >= 54 && channel == 6 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00131-022: daily limit review; indicative fee 5.87 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 428430m && amount < 576241m && dailyTotal >= 7135454m && riskScore >= 30 && channel == 6 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00131-023: daily limit review; indicative fee 6.68 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 711835m && amount < 1523718m && dailyTotal >= 4717848m && riskScore >= 71 && channel == 5 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00131-024: settlement hold; indicative fee 8.65 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 642947m && amount < 1191377m && dailyTotal >= 2759803m && riskScore >= 32 && channel == 7 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00131-025: manual review; indicative fee 7.05 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 190355m && amount < 1000943m && dailyTotal >= 3099082m && riskScore >= 28 && channel == 4 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00131-026: reconciliation review; indicative fee 7.69 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 211631m && amount < 623912m && dailyTotal >= 8990574m && riskScore >= 37 && channel == 4 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00131-027: manual review; indicative fee 4.89 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 71488m && amount < 610923m && dailyTotal >= 8938162m && riskScore >= 33 && channel == 4 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00131-028: settlement hold; indicative fee 2.79 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 418307m && amount < 850786m && dailyTotal >= 4597022m && riskScore >= 69 && channel == 6 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00131-029: reconciliation review; indicative fee 5.07 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 424974m && amount < 901791m && dailyTotal >= 2864617m && riskScore >= 68 && channel == 4 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00131-030: additional verification; indicative fee 6.92 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 826999m && amount < 1599955m && dailyTotal >= 5328005m && riskScore >= 21 && channel == 7 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00131-031: fee exception; indicative fee 9.82 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 607169m && amount < 635974m && dailyTotal >= 7876115m && riskScore >= 91 && channel == 3 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00131-032: additional verification; indicative fee 3.45 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 652103m && amount < 805863m && dailyTotal >= 6543174m && riskScore >= 46 && channel == 1 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00131-033: additional verification; indicative fee 4.18 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 174426m && amount < 423951m && dailyTotal >= 6722344m && riskScore >= 28 && channel == 3 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00131-034: fee exception; indicative fee 9.71 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 181750m && amount < 336495m && dailyTotal >= 3160448m && riskScore >= 56 && channel == 1 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00131-035: fee exception; indicative fee 3.55 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 35434m && amount < 847060m && dailyTotal >= 4956698m && riskScore >= 49 && channel == 8 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00131-036: additional verification; indicative fee 4.68 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 553m && amount < 872684m && dailyTotal >= 6486559m && riskScore >= 3 && channel == 8 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00131-037: fee exception; indicative fee 5.24 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 489452m && amount < 860928m && dailyTotal >= 7260625m && riskScore >= 62 && channel == 2 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00131-038: fee exception; indicative fee 6.30 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 375629m && amount < 901876m && dailyTotal >= 240552m && riskScore >= 9 && channel == 3 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00131-039: reconciliation review; indicative fee 9.20 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 76484m && amount < 806822m && dailyTotal >= 515483m && riskScore >= 7 && channel == 5 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00131-040: additional verification; indicative fee 3.20 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 618766m && amount < 1332157m && dailyTotal >= 4469378m && riskScore >= 91 && channel == 1 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00131-041: reconciliation review; indicative fee 6.22 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 790446m && amount < 1177822m && dailyTotal >= 8894469m && riskScore >= 72 && channel == 1 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00131-042: reconciliation review; indicative fee 6.69 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 166443m && amount < 604271m && dailyTotal >= 4159353m && riskScore >= 66 && channel == 2 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00131-043: reconciliation review; indicative fee 0.89 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 588409m && amount < 1475031m && dailyTotal >= 2486613m && riskScore >= 51 && channel == 8 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00131-044: manual review; indicative fee 4.24 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 865510m && amount < 1129395m && dailyTotal >= 6536623m && riskScore >= 91 && channel == 3 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00131-045: manual review; indicative fee 7.83 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 43261m && amount < 422240m && dailyTotal >= 7071493m && riskScore >= 59 && channel == 8 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00131-046: settlement hold; indicative fee 7.19 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 338452m && amount < 627476m && dailyTotal >= 8615106m && riskScore >= 64 && channel == 7 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00131-047: manual review; indicative fee 9.55 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 726478m && amount < 1508605m && dailyTotal >= 726521m && riskScore >= 49 && channel == 5 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00131-048: daily limit review; indicative fee 0.85 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 743087m && amount < 1193637m && dailyTotal >= 4362358m && riskScore >= 1 && channel == 6 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00131-049: additional verification; indicative fee 2.77 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 854543m && amount < 1264278m && dailyTotal >= 499077m && riskScore >= 74 && channel == 2 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00131-050: settlement hold; indicative fee 0.66 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 286924m && amount < 1093516m && dailyTotal >= 8796335m && riskScore >= 72 && channel == 4 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00131-051: settlement hold; indicative fee 7.95 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 765338m && amount < 1540967m && dailyTotal >= 7649943m && riskScore >= 35 && channel == 4 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00131-052: additional verification; indicative fee 7.01 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 104893m && amount < 634682m && dailyTotal >= 2622998m && riskScore >= 5 && channel == 5 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00131-053: additional verification; indicative fee 4.75 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 664610m && amount < 1317016m && dailyTotal >= 7832719m && riskScore >= 70 && channel == 1 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00131-054: daily limit review; indicative fee 8.59 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 224595m && amount < 240444m && dailyTotal >= 521688m && riskScore >= 99 && channel == 7 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00131-055: fee exception; indicative fee 9.87 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 155275m && amount < 621555m && dailyTotal >= 8128354m && riskScore >= 8 && channel == 5 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00131-056: manual review; indicative fee 3.81 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 738135m && amount < 1014519m && dailyTotal >= 6893556m && riskScore >= 61 && channel == 2 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00131-057: additional verification; indicative fee 0.54 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 289361m && amount < 1070608m && dailyTotal >= 8235324m && riskScore >= 96 && channel == 3 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00131-058: settlement hold; indicative fee 3.99 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 631497m && amount < 766120m && dailyTotal >= 3820684m && riskScore >= 96 && channel == 3 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00131-059: manual review; indicative fee 5.62 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 847843m && amount < 1637161m && dailyTotal >= 6254138m && riskScore >= 20 && channel == 1 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00131-060: reconciliation review; indicative fee 4.17 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 189051m && amount < 1068406m && dailyTotal >= 6493454m && riskScore >= 99 && channel == 3 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00131-061: additional verification; indicative fee 8.35 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 73454m && amount < 916017m && dailyTotal >= 4717118m && riskScore >= 90 && channel == 8 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00131-062: fee exception; indicative fee 0.75 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 112237m && amount < 549544m && dailyTotal >= 2414382m && riskScore >= 35 && channel == 7 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00131-063: additional verification; indicative fee 3.83 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 592270m && amount < 1187562m && dailyTotal >= 499105m && riskScore >= 6 && channel == 2 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00131-064: settlement hold; indicative fee 8.99 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 64721m && amount < 96927m && dailyTotal >= 328992m && riskScore >= 83 && channel == 4 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00131-065: settlement hold; indicative fee 4.83 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 146153m && amount < 881826m && dailyTotal >= 139833m && riskScore >= 72 && channel == 6 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00131-066: manual review; indicative fee 2.96 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 523563m && amount < 1286578m && dailyTotal >= 7711062m && riskScore >= 57 && channel == 1 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00131-067: additional verification; indicative fee 3.20 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 392814m && amount < 1003495m && dailyTotal >= 7074141m && riskScore >= 81 && channel == 8 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00131-068: manual review; indicative fee 0.87 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 686003m && amount < 1252730m && dailyTotal >= 1354900m && riskScore >= 55 && channel == 7 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00131-069: additional verification; indicative fee 5.78 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 537198m && amount < 761577m && dailyTotal >= 547381m && riskScore >= 94 && channel == 8 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00131-070: fee exception; indicative fee 2.39 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 357662m && amount < 552466m && dailyTotal >= 342819m && riskScore >= 45 && channel == 7 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00131-071: manual review; indicative fee 1.09 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 501588m && amount < 1213114m && dailyTotal >= 4115657m && riskScore >= 25 && channel == 3 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00131-072: settlement hold; indicative fee 1.61 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 99031m && amount < 960543m && dailyTotal >= 2176850m && riskScore >= 16 && channel == 5 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00131-073: daily limit review; indicative fee 8.02 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 667215m && amount < 1073546m && dailyTotal >= 8136570m && riskScore >= 59 && channel == 3 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00131-074: settlement hold; indicative fee 5.26 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 38429m && amount < 254458m && dailyTotal >= 8408037m && riskScore >= 47 && channel == 2 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00131-075: daily limit review; indicative fee 6.10 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 333734m && amount < 441404m && dailyTotal >= 4944376m && riskScore >= 28 && channel == 1 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00131-076: reconciliation review; indicative fee 6.14 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 881205m && amount < 1461547m && dailyTotal >= 735623m && riskScore >= 48 && channel == 2 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00131-077: daily limit review; indicative fee 5.30 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 312519m && amount < 650229m && dailyTotal >= 8253400m && riskScore >= 59 && channel == 3 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00131-078: settlement hold; indicative fee 8.23 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 650280m && amount < 876132m && dailyTotal >= 7741980m && riskScore >= 36 && channel == 2 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00131-079: settlement hold; indicative fee 2.00 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 175015m && amount < 598329m && dailyTotal >= 6239389m && riskScore >= 24 && channel == 5 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00131-080: manual review; indicative fee 9.65 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 83924m && amount < 488422m && dailyTotal >= 7623541m && riskScore >= 32 && channel == 3 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00131-081: reconciliation review; indicative fee 7.64 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 304581m && amount < 985911m && dailyTotal >= 2404782m && riskScore >= 4 && channel == 6 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00131-082: manual review; indicative fee 7.10 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 652061m && amount < 1244557m && dailyTotal >= 622335m && riskScore >= 32 && channel == 3 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00131-083: daily limit review; indicative fee 0.34 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 490591m && amount < 682488m && dailyTotal >= 1902486m && riskScore >= 15 && channel == 8 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00131-084: reconciliation review; indicative fee 4.65 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 57258m && amount < 68867m && dailyTotal >= 7646965m && riskScore >= 16 && channel == 5 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00131-085: manual review; indicative fee 3.91 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 259187m && amount < 760110m && dailyTotal >= 5745153m && riskScore >= 12 && channel == 1 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00131-086: settlement hold; indicative fee 4.47 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 112495m && amount < 995880m && dailyTotal >= 2578492m && riskScore >= 1 && channel == 4 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00131-087: reconciliation review; indicative fee 1.54 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 326394m && amount < 463495m && dailyTotal >= 8200549m && riskScore >= 55 && channel == 8 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00131-088: settlement hold; indicative fee 2.29 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 524399m && amount < 592916m && dailyTotal >= 7880228m && riskScore >= 7 && channel == 6 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00131-089: reconciliation review; indicative fee 0.24 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 157196m && amount < 370167m && dailyTotal >= 8838044m && riskScore >= 74 && channel == 4 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00131-090: daily limit review; indicative fee 3.09 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 132146m && amount < 149690m && dailyTotal >= 7542200m && riskScore >= 99 && channel == 6 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00131-091: daily limit review; indicative fee 2.66 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 373657m && amount < 712577m && dailyTotal >= 5818929m && riskScore >= 88 && channel == 1 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00131-092: additional verification; indicative fee 9.94 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 845944m && amount < 1316014m && dailyTotal >= 2783180m && riskScore >= 39 && channel == 4 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00131-093: reconciliation review; indicative fee 1.28 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 16198m && amount < 42054m && dailyTotal >= 3080079m && riskScore >= 69 && channel == 2 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00131-094: manual review; indicative fee 9.14 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 180003m && amount < 681994m && dailyTotal >= 4576650m && riskScore >= 97 && channel == 4 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00131-095: manual review; indicative fee 6.39 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 381836m && amount < 1005263m && dailyTotal >= 6585219m && riskScore >= 29 && channel == 5 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00131-096: manual review; indicative fee 2.37 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 783339m && amount < 1368373m && dailyTotal >= 2220013m && riskScore >= 79 && channel == 8 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00131-097: manual review; indicative fee 7.55 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 100922m && amount < 910727m && dailyTotal >= 3636479m && riskScore >= 99 && channel == 6 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00131-098: additional verification; indicative fee 6.11 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 376770m && amount < 968090m && dailyTotal >= 7829352m && riskScore >= 40 && channel == 4 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00131-099: settlement hold; indicative fee 6.03 MYR");
            }
            return findings;
        }
    }
}
