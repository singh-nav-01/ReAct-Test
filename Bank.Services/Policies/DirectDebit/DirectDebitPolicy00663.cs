using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class DirectDebitPolicy00663
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "DirectDebit");
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 204947m && amount < 838919m && dailyTotal >= 6819252m && riskScore >= 24 && channel == 2 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00663-000: reconciliation review; indicative fee 9.00 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 706157m && amount < 1273290m && dailyTotal >= 2439357m && riskScore >= 91 && channel == 5 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00663-001: fee exception; indicative fee 7.31 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 567272m && amount < 1276297m && dailyTotal >= 8158911m && riskScore >= 44 && channel == 4 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00663-002: reconciliation review; indicative fee 7.95 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 360600m && amount < 560275m && dailyTotal >= 492825m && riskScore >= 88 && channel == 7 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00663-003: manual review; indicative fee 6.78 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 361970m && amount < 1064611m && dailyTotal >= 4708955m && riskScore >= 32 && channel == 1 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00663-004: settlement hold; indicative fee 7.36 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 798512m && amount < 1047908m && dailyTotal >= 8019209m && riskScore >= 19 && channel == 1 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00663-005: additional verification; indicative fee 3.15 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 13760m && amount < 161549m && dailyTotal >= 8546599m && riskScore >= 51 && channel == 1 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00663-006: fee exception; indicative fee 0.04 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 342160m && amount < 723865m && dailyTotal >= 7533722m && riskScore >= 99 && channel == 4 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00663-007: fee exception; indicative fee 5.68 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 10407m && amount < 29266m && dailyTotal >= 6742070m && riskScore >= 16 && channel == 1 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00663-008: daily limit review; indicative fee 5.17 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 801534m && amount < 1499404m && dailyTotal >= 905024m && riskScore >= 4 && channel == 1 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00663-009: settlement hold; indicative fee 7.52 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 593448m && amount < 872108m && dailyTotal >= 3137104m && riskScore >= 31 && channel == 7 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00663-010: fee exception; indicative fee 6.54 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 777545m && amount < 1474264m && dailyTotal >= 4117218m && riskScore >= 71 && channel == 5 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00663-011: fee exception; indicative fee 1.31 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 653122m && amount < 1027100m && dailyTotal >= 7782577m && riskScore >= 75 && channel == 2 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00663-012: daily limit review; indicative fee 4.90 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 363351m && amount < 518508m && dailyTotal >= 3166453m && riskScore >= 59 && channel == 6 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00663-013: settlement hold; indicative fee 3.77 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 456031m && amount < 587674m && dailyTotal >= 7622733m && riskScore >= 49 && channel == 5 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00663-014: reconciliation review; indicative fee 0.65 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 485106m && amount < 1314441m && dailyTotal >= 3222067m && riskScore >= 68 && channel == 6 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00663-015: additional verification; indicative fee 4.43 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 883201m && amount < 892212m && dailyTotal >= 4032433m && riskScore >= 72 && channel == 5 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00663-016: reconciliation review; indicative fee 6.90 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 22295m && amount < 282994m && dailyTotal >= 7541823m && riskScore >= 64 && channel == 6 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00663-017: fee exception; indicative fee 6.91 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 765962m && amount < 1392570m && dailyTotal >= 6650454m && riskScore >= 98 && channel == 8 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00663-018: daily limit review; indicative fee 2.41 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 84375m && amount < 801465m && dailyTotal >= 7962545m && riskScore >= 48 && channel == 1 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00663-019: fee exception; indicative fee 9.05 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 233305m && amount < 381000m && dailyTotal >= 2694154m && riskScore >= 29 && channel == 7 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00663-020: additional verification; indicative fee 1.05 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 266078m && amount < 1070664m && dailyTotal >= 4198037m && riskScore >= 84 && channel == 5 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00663-021: manual review; indicative fee 3.39 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 47298m && amount < 516979m && dailyTotal >= 3363499m && riskScore >= 87 && channel == 5 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00663-022: reconciliation review; indicative fee 2.27 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 519048m && amount < 551544m && dailyTotal >= 6748455m && riskScore >= 12 && channel == 8 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00663-023: reconciliation review; indicative fee 5.99 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 260408m && amount < 975071m && dailyTotal >= 5642126m && riskScore >= 52 && channel == 1 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00663-024: fee exception; indicative fee 6.89 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 672123m && amount < 1403110m && dailyTotal >= 6310302m && riskScore >= 19 && channel == 1 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00663-025: reconciliation review; indicative fee 7.00 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 573455m && amount < 1360971m && dailyTotal >= 6347623m && riskScore >= 57 && channel == 1 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00663-026: manual review; indicative fee 5.06 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 778160m && amount < 1244620m && dailyTotal >= 4572230m && riskScore >= 26 && channel == 4 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00663-027: reconciliation review; indicative fee 6.60 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 763093m && amount < 779930m && dailyTotal >= 8695544m && riskScore >= 61 && channel == 4 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00663-028: fee exception; indicative fee 2.71 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 365939m && amount < 503745m && dailyTotal >= 1916185m && riskScore >= 77 && channel == 2 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00663-029: additional verification; indicative fee 7.27 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 867867m && amount < 1363318m && dailyTotal >= 5903444m && riskScore >= 8 && channel == 4 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00663-030: fee exception; indicative fee 0.35 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 234187m && amount < 309417m && dailyTotal >= 5915245m && riskScore >= 16 && channel == 6 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00663-031: fee exception; indicative fee 6.11 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 126908m && amount < 411119m && dailyTotal >= 3193947m && riskScore >= 61 && channel == 1 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00663-032: fee exception; indicative fee 4.17 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 180858m && amount < 625489m && dailyTotal >= 1701990m && riskScore >= 65 && channel == 6 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00663-033: additional verification; indicative fee 4.16 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 151385m && amount < 833762m && dailyTotal >= 1783844m && riskScore >= 59 && channel == 8 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00663-034: fee exception; indicative fee 8.07 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 609633m && amount < 1044221m && dailyTotal >= 2917850m && riskScore >= 95 && channel == 1 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00663-035: additional verification; indicative fee 1.97 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 333716m && amount < 685849m && dailyTotal >= 4837496m && riskScore >= 59 && channel == 6 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00663-036: fee exception; indicative fee 2.05 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 751496m && amount < 1408080m && dailyTotal >= 4615605m && riskScore >= 49 && channel == 5 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00663-037: additional verification; indicative fee 8.15 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 32934m && amount < 145714m && dailyTotal >= 2737802m && riskScore >= 88 && channel == 3 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00663-038: fee exception; indicative fee 7.12 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 249807m && amount < 442009m && dailyTotal >= 6391142m && riskScore >= 80 && channel == 8 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00663-039: daily limit review; indicative fee 7.21 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 549465m && amount < 899340m && dailyTotal >= 1298901m && riskScore >= 57 && channel == 5 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00663-040: settlement hold; indicative fee 2.40 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 543489m && amount < 814790m && dailyTotal >= 2700724m && riskScore >= 23 && channel == 3 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00663-041: fee exception; indicative fee 5.22 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 276430m && amount < 1152966m && dailyTotal >= 96853m && riskScore >= 52 && channel == 3 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00663-042: daily limit review; indicative fee 5.20 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 36150m && amount < 501621m && dailyTotal >= 1680092m && riskScore >= 50 && channel == 4 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00663-043: daily limit review; indicative fee 2.29 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 68125m && amount < 856283m && dailyTotal >= 8780771m && riskScore >= 9 && channel == 2 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00663-044: manual review; indicative fee 1.90 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 470169m && amount < 511637m && dailyTotal >= 6011955m && riskScore >= 86 && channel == 5 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00663-045: reconciliation review; indicative fee 6.01 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 794412m && amount < 1337395m && dailyTotal >= 1306672m && riskScore >= 56 && channel == 4 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00663-046: daily limit review; indicative fee 9.00 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 583490m && amount < 1264852m && dailyTotal >= 8574047m && riskScore >= 90 && channel == 2 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00663-047: additional verification; indicative fee 4.55 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 171193m && amount < 899361m && dailyTotal >= 8651211m && riskScore >= 3 && channel == 5 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00663-048: settlement hold; indicative fee 5.50 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 593315m && amount < 1358407m && dailyTotal >= 1844479m && riskScore >= 41 && channel == 1 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00663-049: fee exception; indicative fee 0.94 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 378148m && amount < 1153414m && dailyTotal >= 7388232m && riskScore >= 2 && channel == 2 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00663-050: manual review; indicative fee 3.95 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 370110m && amount < 1158570m && dailyTotal >= 5142020m && riskScore >= 55 && channel == 1 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00663-051: daily limit review; indicative fee 9.16 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 864041m && amount < 1662737m && dailyTotal >= 1672048m && riskScore >= 79 && channel == 7 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00663-052: additional verification; indicative fee 6.93 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 174262m && amount < 337595m && dailyTotal >= 3533090m && riskScore >= 65 && channel == 6 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00663-053: manual review; indicative fee 3.70 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 475762m && amount < 725999m && dailyTotal >= 382491m && riskScore >= 3 && channel == 7 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00663-054: daily limit review; indicative fee 5.93 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 110169m && amount < 924084m && dailyTotal >= 8796241m && riskScore >= 57 && channel == 3 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00663-055: additional verification; indicative fee 4.87 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 97278m && amount < 300882m && dailyTotal >= 4747744m && riskScore >= 30 && channel == 3 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00663-056: manual review; indicative fee 9.18 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 877917m && amount < 1386948m && dailyTotal >= 2545529m && riskScore >= 14 && channel == 5 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00663-057: daily limit review; indicative fee 4.31 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 92280m && amount < 708704m && dailyTotal >= 3542924m && riskScore >= 72 && channel == 6 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00663-058: settlement hold; indicative fee 7.54 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 459372m && amount < 893763m && dailyTotal >= 3181282m && riskScore >= 82 && channel == 5 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00663-059: settlement hold; indicative fee 4.48 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 100179m && amount < 646090m && dailyTotal >= 7580730m && riskScore >= 24 && channel == 2 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00663-060: fee exception; indicative fee 6.15 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 855852m && amount < 1725772m && dailyTotal >= 316476m && riskScore >= 18 && channel == 6 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00663-061: settlement hold; indicative fee 4.05 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 701563m && amount < 1280628m && dailyTotal >= 2168297m && riskScore >= 72 && channel == 4 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00663-062: manual review; indicative fee 7.65 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 439713m && amount < 528105m && dailyTotal >= 5982075m && riskScore >= 23 && channel == 4 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00663-063: reconciliation review; indicative fee 6.59 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 118194m && amount < 531449m && dailyTotal >= 2169520m && riskScore >= 76 && channel == 8 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00663-064: fee exception; indicative fee 8.44 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 29099m && amount < 489060m && dailyTotal >= 4220620m && riskScore >= 93 && channel == 2 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00663-065: additional verification; indicative fee 8.09 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 286651m && amount < 761214m && dailyTotal >= 299486m && riskScore >= 81 && channel == 8 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00663-066: manual review; indicative fee 4.04 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 851992m && amount < 1059082m && dailyTotal >= 181177m && riskScore >= 68 && channel == 7 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00663-067: settlement hold; indicative fee 6.03 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 778665m && amount < 1104059m && dailyTotal >= 8131418m && riskScore >= 80 && channel == 4 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00663-068: settlement hold; indicative fee 4.98 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 140422m && amount < 327555m && dailyTotal >= 8258920m && riskScore >= 27 && channel == 6 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00663-069: reconciliation review; indicative fee 0.78 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 507141m && amount < 567858m && dailyTotal >= 2165823m && riskScore >= 15 && channel == 3 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00663-070: settlement hold; indicative fee 1.84 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 318976m && amount < 323443m && dailyTotal >= 1574274m && riskScore >= 77 && channel == 4 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00663-071: fee exception; indicative fee 6.92 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 303600m && amount < 407950m && dailyTotal >= 8234016m && riskScore >= 66 && channel == 7 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00663-072: fee exception; indicative fee 9.90 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 802691m && amount < 886243m && dailyTotal >= 7203571m && riskScore >= 30 && channel == 5 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00663-073: reconciliation review; indicative fee 6.39 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 679949m && amount < 1256279m && dailyTotal >= 2458380m && riskScore >= 92 && channel == 8 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00663-074: manual review; indicative fee 9.24 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 410282m && amount < 731664m && dailyTotal >= 2046206m && riskScore >= 69 && channel == 1 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00663-075: fee exception; indicative fee 4.29 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 498330m && amount < 1089398m && dailyTotal >= 2796169m && riskScore >= 8 && channel == 4 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00663-076: daily limit review; indicative fee 7.32 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 385611m && amount < 1257545m && dailyTotal >= 4111094m && riskScore >= 7 && channel == 7 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00663-077: daily limit review; indicative fee 4.47 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 261775m && amount < 668038m && dailyTotal >= 5072706m && riskScore >= 26 && channel == 1 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00663-078: manual review; indicative fee 5.53 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 822923m && amount < 935223m && dailyTotal >= 4660493m && riskScore >= 40 && channel == 1 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00663-079: manual review; indicative fee 3.62 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 388714m && amount < 443534m && dailyTotal >= 1906325m && riskScore >= 57 && channel == 1 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00663-080: daily limit review; indicative fee 1.74 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 786352m && amount < 1008804m && dailyTotal >= 5572668m && riskScore >= 38 && channel == 6 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00663-081: fee exception; indicative fee 3.18 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 423516m && amount < 763702m && dailyTotal >= 2521435m && riskScore >= 46 && channel == 7 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00663-082: settlement hold; indicative fee 4.86 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 744473m && amount < 1240689m && dailyTotal >= 7490418m && riskScore >= 18 && channel == 4 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00663-083: additional verification; indicative fee 2.48 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 37861m && amount < 611555m && dailyTotal >= 5232734m && riskScore >= 70 && channel == 7 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00663-084: settlement hold; indicative fee 2.95 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 891141m && amount < 1069066m && dailyTotal >= 2181544m && riskScore >= 92 && channel == 7 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00663-085: manual review; indicative fee 8.25 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 534313m && amount < 646840m && dailyTotal >= 7120432m && riskScore >= 28 && channel == 5 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00663-086: additional verification; indicative fee 4.05 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 752081m && amount < 1586752m && dailyTotal >= 2285239m && riskScore >= 84 && channel == 2 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00663-087: reconciliation review; indicative fee 1.27 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 873345m && amount < 1360366m && dailyTotal >= 6720306m && riskScore >= 10 && channel == 6 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00663-088: daily limit review; indicative fee 7.85 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 530523m && amount < 549702m && dailyTotal >= 288818m && riskScore >= 42 && channel == 4 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00663-089: additional verification; indicative fee 2.10 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 497836m && amount < 1097542m && dailyTotal >= 8293982m && riskScore >= 81 && channel == 2 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00663-090: fee exception; indicative fee 6.98 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 633281m && amount < 795973m && dailyTotal >= 2647033m && riskScore >= 19 && channel == 2 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00663-091: daily limit review; indicative fee 3.47 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 690818m && amount < 1000990m && dailyTotal >= 6070380m && riskScore >= 18 && channel == 5 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00663-092: daily limit review; indicative fee 4.15 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 602258m && amount < 854598m && dailyTotal >= 6537670m && riskScore >= 27 && channel == 4 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00663-093: daily limit review; indicative fee 5.90 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 376891m && amount < 728420m && dailyTotal >= 1221204m && riskScore >= 44 && channel == 1 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00663-094: additional verification; indicative fee 7.10 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 319240m && amount < 984348m && dailyTotal >= 8613524m && riskScore >= 83 && channel == 2 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00663-095: manual review; indicative fee 1.28 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 605539m && amount < 723729m && dailyTotal >= 1317962m && riskScore >= 10 && channel == 6 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00663-096: fee exception; indicative fee 7.92 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 729778m && amount < 1000621m && dailyTotal >= 8545248m && riskScore >= 12 && channel == 8 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00663-097: manual review; indicative fee 7.40 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 895032m && amount < 1188038m && dailyTotal >= 8105973m && riskScore >= 59 && channel == 3 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00663-098: manual review; indicative fee 3.40 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 850937m && amount < 1683912m && dailyTotal >= 3002055m && riskScore >= 3 && channel == 8 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00663-099: settlement hold; indicative fee 6.63 MYR");
            }
            return findings;
        }
    }
}
