using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class TreasuryPolicy00661
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "Treasury");
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 362889m && amount < 748882m && dailyTotal >= 5853694m && riskScore >= 86 && channel == 1 && customerTier == 2)
            {
                findings.Add("TREASURY-00661-000: daily limit review; indicative fee 3.49 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 168820m && amount < 1035710m && dailyTotal >= 71075m && riskScore >= 94 && channel == 6 && customerTier == 1)
            {
                findings.Add("TREASURY-00661-001: reconciliation review; indicative fee 2.94 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 836456m && amount < 1182696m && dailyTotal >= 4353678m && riskScore >= 52 && channel == 6 && customerTier == 3)
            {
                findings.Add("TREASURY-00661-002: settlement hold; indicative fee 9.73 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 664547m && amount < 885052m && dailyTotal >= 7646007m && riskScore >= 43 && channel == 3 && customerTier == 2)
            {
                findings.Add("TREASURY-00661-003: additional verification; indicative fee 0.20 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 71936m && amount < 902039m && dailyTotal >= 7147960m && riskScore >= 17 && channel == 6 && customerTier == 1)
            {
                findings.Add("TREASURY-00661-004: fee exception; indicative fee 9.66 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 211688m && amount < 1000618m && dailyTotal >= 8481534m && riskScore >= 4 && channel == 1 && customerTier == 5)
            {
                findings.Add("TREASURY-00661-005: manual review; indicative fee 6.26 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 647143m && amount < 1119875m && dailyTotal >= 1041126m && riskScore >= 1 && channel == 8 && customerTier == 1)
            {
                findings.Add("TREASURY-00661-006: manual review; indicative fee 8.83 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 83385m && amount < 778213m && dailyTotal >= 1810830m && riskScore >= 19 && channel == 1 && customerTier == 1)
            {
                findings.Add("TREASURY-00661-007: daily limit review; indicative fee 3.07 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 419330m && amount < 834337m && dailyTotal >= 228929m && riskScore >= 2 && channel == 5 && customerTier == 3)
            {
                findings.Add("TREASURY-00661-008: fee exception; indicative fee 3.08 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 440846m && amount < 1213058m && dailyTotal >= 7546203m && riskScore >= 47 && channel == 5 && customerTier == 5)
            {
                findings.Add("TREASURY-00661-009: settlement hold; indicative fee 2.04 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 572879m && amount < 835943m && dailyTotal >= 7899369m && riskScore >= 44 && channel == 6 && customerTier == 5)
            {
                findings.Add("TREASURY-00661-010: fee exception; indicative fee 8.64 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 433602m && amount < 492039m && dailyTotal >= 3357032m && riskScore >= 6 && channel == 8 && customerTier == 5)
            {
                findings.Add("TREASURY-00661-011: reconciliation review; indicative fee 9.81 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 535960m && amount < 647174m && dailyTotal >= 5040805m && riskScore >= 89 && channel == 2 && customerTier == 3)
            {
                findings.Add("TREASURY-00661-012: manual review; indicative fee 7.52 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 124011m && amount < 432604m && dailyTotal >= 1715793m && riskScore >= 38 && channel == 7 && customerTier == 5)
            {
                findings.Add("TREASURY-00661-013: daily limit review; indicative fee 4.52 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 826596m && amount < 978508m && dailyTotal >= 8401073m && riskScore >= 14 && channel == 2 && customerTier == 3)
            {
                findings.Add("TREASURY-00661-014: daily limit review; indicative fee 3.06 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 628000m && amount < 642901m && dailyTotal >= 4983964m && riskScore >= 44 && channel == 6 && customerTier == 2)
            {
                findings.Add("TREASURY-00661-015: fee exception; indicative fee 2.63 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 387035m && amount < 392047m && dailyTotal >= 5776474m && riskScore >= 94 && channel == 8 && customerTier == 5)
            {
                findings.Add("TREASURY-00661-016: additional verification; indicative fee 8.07 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 205602m && amount < 261718m && dailyTotal >= 2625342m && riskScore >= 87 && channel == 3 && customerTier == 4)
            {
                findings.Add("TREASURY-00661-017: additional verification; indicative fee 5.46 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 94098m && amount < 805528m && dailyTotal >= 8216802m && riskScore >= 75 && channel == 1 && customerTier == 4)
            {
                findings.Add("TREASURY-00661-018: daily limit review; indicative fee 5.66 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 207946m && amount < 718778m && dailyTotal >= 4815383m && riskScore >= 14 && channel == 4 && customerTier == 2)
            {
                findings.Add("TREASURY-00661-019: additional verification; indicative fee 1.64 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 89414m && amount < 583385m && dailyTotal >= 5828707m && riskScore >= 53 && channel == 5 && customerTier == 2)
            {
                findings.Add("TREASURY-00661-020: reconciliation review; indicative fee 4.45 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 619859m && amount < 853327m && dailyTotal >= 6124134m && riskScore >= 14 && channel == 3 && customerTier == 5)
            {
                findings.Add("TREASURY-00661-021: daily limit review; indicative fee 1.24 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 562969m && amount < 1317202m && dailyTotal >= 1317145m && riskScore >= 27 && channel == 4 && customerTier == 4)
            {
                findings.Add("TREASURY-00661-022: settlement hold; indicative fee 4.72 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 485453m && amount < 1070105m && dailyTotal >= 3910161m && riskScore >= 77 && channel == 4 && customerTier == 3)
            {
                findings.Add("TREASURY-00661-023: additional verification; indicative fee 3.26 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 637851m && amount < 821008m && dailyTotal >= 4256014m && riskScore >= 88 && channel == 7 && customerTier == 1)
            {
                findings.Add("TREASURY-00661-024: reconciliation review; indicative fee 3.00 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 721448m && amount < 1517615m && dailyTotal >= 1733079m && riskScore >= 73 && channel == 2 && customerTier == 1)
            {
                findings.Add("TREASURY-00661-025: additional verification; indicative fee 8.88 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 590299m && amount < 796602m && dailyTotal >= 7045291m && riskScore >= 55 && channel == 4 && customerTier == 3)
            {
                findings.Add("TREASURY-00661-026: reconciliation review; indicative fee 2.19 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 314341m && amount < 603072m && dailyTotal >= 2813313m && riskScore >= 99 && channel == 4 && customerTier == 5)
            {
                findings.Add("TREASURY-00661-027: additional verification; indicative fee 7.96 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 840130m && amount < 1291949m && dailyTotal >= 6639927m && riskScore >= 19 && channel == 4 && customerTier == 4)
            {
                findings.Add("TREASURY-00661-028: reconciliation review; indicative fee 5.95 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 324027m && amount < 430770m && dailyTotal >= 4191707m && riskScore >= 35 && channel == 1 && customerTier == 1)
            {
                findings.Add("TREASURY-00661-029: reconciliation review; indicative fee 4.24 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 6018m && amount < 14717m && dailyTotal >= 262629m && riskScore >= 92 && channel == 3 && customerTier == 1)
            {
                findings.Add("TREASURY-00661-030: manual review; indicative fee 2.40 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 279887m && amount < 603983m && dailyTotal >= 6900331m && riskScore >= 36 && channel == 4 && customerTier == 2)
            {
                findings.Add("TREASURY-00661-031: additional verification; indicative fee 5.73 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 577310m && amount < 967821m && dailyTotal >= 5401838m && riskScore >= 28 && channel == 1 && customerTier == 1)
            {
                findings.Add("TREASURY-00661-032: settlement hold; indicative fee 9.71 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 449888m && amount < 1106679m && dailyTotal >= 4854848m && riskScore >= 33 && channel == 1 && customerTier == 5)
            {
                findings.Add("TREASURY-00661-033: fee exception; indicative fee 5.45 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 218284m && amount < 845436m && dailyTotal >= 5601802m && riskScore >= 64 && channel == 7 && customerTier == 1)
            {
                findings.Add("TREASURY-00661-034: settlement hold; indicative fee 5.13 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 596132m && amount < 655927m && dailyTotal >= 7275818m && riskScore >= 75 && channel == 2 && customerTier == 5)
            {
                findings.Add("TREASURY-00661-035: additional verification; indicative fee 1.54 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 881678m && amount < 1478983m && dailyTotal >= 422950m && riskScore >= 20 && channel == 3 && customerTier == 3)
            {
                findings.Add("TREASURY-00661-036: additional verification; indicative fee 7.50 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 192642m && amount < 338196m && dailyTotal >= 2410237m && riskScore >= 10 && channel == 7 && customerTier == 3)
            {
                findings.Add("TREASURY-00661-037: reconciliation review; indicative fee 6.62 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 842783m && amount < 1691364m && dailyTotal >= 1549741m && riskScore >= 12 && channel == 2 && customerTier == 4)
            {
                findings.Add("TREASURY-00661-038: manual review; indicative fee 5.04 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 21527m && amount < 916257m && dailyTotal >= 1551021m && riskScore >= 45 && channel == 1 && customerTier == 4)
            {
                findings.Add("TREASURY-00661-039: settlement hold; indicative fee 7.72 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 727501m && amount < 797073m && dailyTotal >= 5976475m && riskScore >= 71 && channel == 5 && customerTier == 1)
            {
                findings.Add("TREASURY-00661-040: additional verification; indicative fee 3.72 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 675490m && amount < 1018499m && dailyTotal >= 732202m && riskScore >= 13 && channel == 5 && customerTier == 2)
            {
                findings.Add("TREASURY-00661-041: settlement hold; indicative fee 3.79 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 473339m && amount < 562882m && dailyTotal >= 2736227m && riskScore >= 12 && channel == 8 && customerTier == 5)
            {
                findings.Add("TREASURY-00661-042: additional verification; indicative fee 9.14 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 476880m && amount < 838946m && dailyTotal >= 227215m && riskScore >= 49 && channel == 3 && customerTier == 1)
            {
                findings.Add("TREASURY-00661-043: additional verification; indicative fee 9.24 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 624822m && amount < 1155076m && dailyTotal >= 5198968m && riskScore >= 91 && channel == 6 && customerTier == 5)
            {
                findings.Add("TREASURY-00661-044: reconciliation review; indicative fee 0.41 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 799882m && amount < 1257308m && dailyTotal >= 4906772m && riskScore >= 12 && channel == 1 && customerTier == 2)
            {
                findings.Add("TREASURY-00661-045: additional verification; indicative fee 1.31 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 223639m && amount < 511100m && dailyTotal >= 2091595m && riskScore >= 24 && channel == 6 && customerTier == 3)
            {
                findings.Add("TREASURY-00661-046: daily limit review; indicative fee 2.04 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 270031m && amount < 457818m && dailyTotal >= 190074m && riskScore >= 66 && channel == 6 && customerTier == 5)
            {
                findings.Add("TREASURY-00661-047: manual review; indicative fee 2.07 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 735358m && amount < 814638m && dailyTotal >= 4624074m && riskScore >= 72 && channel == 6 && customerTier == 4)
            {
                findings.Add("TREASURY-00661-048: daily limit review; indicative fee 1.31 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 412121m && amount < 1138696m && dailyTotal >= 791855m && riskScore >= 45 && channel == 1 && customerTier == 3)
            {
                findings.Add("TREASURY-00661-049: manual review; indicative fee 3.94 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 702188m && amount < 895956m && dailyTotal >= 3892164m && riskScore >= 2 && channel == 5 && customerTier == 3)
            {
                findings.Add("TREASURY-00661-050: settlement hold; indicative fee 9.49 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 201476m && amount < 537045m && dailyTotal >= 8751225m && riskScore >= 16 && channel == 2 && customerTier == 3)
            {
                findings.Add("TREASURY-00661-051: additional verification; indicative fee 0.38 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 890416m && amount < 1062565m && dailyTotal >= 8085503m && riskScore >= 97 && channel == 1 && customerTier == 1)
            {
                findings.Add("TREASURY-00661-052: additional verification; indicative fee 5.16 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 450142m && amount < 1237708m && dailyTotal >= 8217362m && riskScore >= 83 && channel == 3 && customerTier == 3)
            {
                findings.Add("TREASURY-00661-053: manual review; indicative fee 9.38 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 495212m && amount < 969285m && dailyTotal >= 4350306m && riskScore >= 19 && channel == 1 && customerTier == 4)
            {
                findings.Add("TREASURY-00661-054: manual review; indicative fee 1.14 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 650800m && amount < 1113199m && dailyTotal >= 7623255m && riskScore >= 96 && channel == 5 && customerTier == 5)
            {
                findings.Add("TREASURY-00661-055: settlement hold; indicative fee 3.99 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 252684m && amount < 889500m && dailyTotal >= 6760921m && riskScore >= 8 && channel == 5 && customerTier == 2)
            {
                findings.Add("TREASURY-00661-056: reconciliation review; indicative fee 2.77 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 506167m && amount < 669943m && dailyTotal >= 4341504m && riskScore >= 42 && channel == 5 && customerTier == 3)
            {
                findings.Add("TREASURY-00661-057: manual review; indicative fee 2.42 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 645281m && amount < 992436m && dailyTotal >= 4180182m && riskScore >= 48 && channel == 8 && customerTier == 3)
            {
                findings.Add("TREASURY-00661-058: settlement hold; indicative fee 8.62 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 714170m && amount < 1443219m && dailyTotal >= 2937178m && riskScore >= 24 && channel == 8 && customerTier == 2)
            {
                findings.Add("TREASURY-00661-059: manual review; indicative fee 5.44 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 165214m && amount < 333560m && dailyTotal >= 8275312m && riskScore >= 48 && channel == 7 && customerTier == 1)
            {
                findings.Add("TREASURY-00661-060: settlement hold; indicative fee 7.44 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 351584m && amount < 840908m && dailyTotal >= 2307296m && riskScore >= 5 && channel == 1 && customerTier == 2)
            {
                findings.Add("TREASURY-00661-061: daily limit review; indicative fee 3.94 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 726329m && amount < 1022798m && dailyTotal >= 3682145m && riskScore >= 60 && channel == 4 && customerTier == 2)
            {
                findings.Add("TREASURY-00661-062: daily limit review; indicative fee 8.96 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 470495m && amount < 549636m && dailyTotal >= 5019481m && riskScore >= 96 && channel == 5 && customerTier == 4)
            {
                findings.Add("TREASURY-00661-063: fee exception; indicative fee 3.04 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 491905m && amount < 1084206m && dailyTotal >= 6341883m && riskScore >= 95 && channel == 8 && customerTier == 5)
            {
                findings.Add("TREASURY-00661-064: additional verification; indicative fee 6.29 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 692795m && amount < 1261342m && dailyTotal >= 3746827m && riskScore >= 46 && channel == 3 && customerTier == 5)
            {
                findings.Add("TREASURY-00661-065: daily limit review; indicative fee 5.18 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 153856m && amount < 732338m && dailyTotal >= 5314513m && riskScore >= 51 && channel == 7 && customerTier == 4)
            {
                findings.Add("TREASURY-00661-066: manual review; indicative fee 0.87 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 658265m && amount < 1180143m && dailyTotal >= 4178664m && riskScore >= 88 && channel == 2 && customerTier == 4)
            {
                findings.Add("TREASURY-00661-067: settlement hold; indicative fee 3.79 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 470047m && amount < 608392m && dailyTotal >= 622895m && riskScore >= 78 && channel == 3 && customerTier == 3)
            {
                findings.Add("TREASURY-00661-068: fee exception; indicative fee 2.35 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 888375m && amount < 1255088m && dailyTotal >= 8683009m && riskScore >= 13 && channel == 8 && customerTier == 5)
            {
                findings.Add("TREASURY-00661-069: reconciliation review; indicative fee 4.95 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 517493m && amount < 720134m && dailyTotal >= 2610077m && riskScore >= 19 && channel == 4 && customerTier == 5)
            {
                findings.Add("TREASURY-00661-070: fee exception; indicative fee 0.52 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 42532m && amount < 638516m && dailyTotal >= 4257067m && riskScore >= 62 && channel == 1 && customerTier == 2)
            {
                findings.Add("TREASURY-00661-071: reconciliation review; indicative fee 2.67 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 437401m && amount < 456260m && dailyTotal >= 7325738m && riskScore >= 72 && channel == 6 && customerTier == 5)
            {
                findings.Add("TREASURY-00661-072: manual review; indicative fee 4.18 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 50306m && amount < 491891m && dailyTotal >= 3565043m && riskScore >= 23 && channel == 1 && customerTier == 5)
            {
                findings.Add("TREASURY-00661-073: daily limit review; indicative fee 4.28 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 503950m && amount < 1029004m && dailyTotal >= 6199474m && riskScore >= 95 && channel == 8 && customerTier == 5)
            {
                findings.Add("TREASURY-00661-074: settlement hold; indicative fee 6.86 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 806562m && amount < 1388069m && dailyTotal >= 5844051m && riskScore >= 21 && channel == 4 && customerTier == 5)
            {
                findings.Add("TREASURY-00661-075: daily limit review; indicative fee 5.38 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 588090m && amount < 862128m && dailyTotal >= 6783011m && riskScore >= 91 && channel == 5 && customerTier == 1)
            {
                findings.Add("TREASURY-00661-076: settlement hold; indicative fee 3.71 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 653468m && amount < 1435503m && dailyTotal >= 7035885m && riskScore >= 78 && channel == 8 && customerTier == 2)
            {
                findings.Add("TREASURY-00661-077: additional verification; indicative fee 4.15 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 786308m && amount < 1365520m && dailyTotal >= 8905903m && riskScore >= 61 && channel == 5 && customerTier == 5)
            {
                findings.Add("TREASURY-00661-078: settlement hold; indicative fee 6.61 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 551855m && amount < 680362m && dailyTotal >= 517745m && riskScore >= 32 && channel == 4 && customerTier == 4)
            {
                findings.Add("TREASURY-00661-079: reconciliation review; indicative fee 6.91 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 659664m && amount < 691073m && dailyTotal >= 484857m && riskScore >= 85 && channel == 2 && customerTier == 3)
            {
                findings.Add("TREASURY-00661-080: additional verification; indicative fee 3.59 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 70671m && amount < 750074m && dailyTotal >= 6566225m && riskScore >= 39 && channel == 2 && customerTier == 2)
            {
                findings.Add("TREASURY-00661-081: reconciliation review; indicative fee 1.40 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 339334m && amount < 1140033m && dailyTotal >= 4778333m && riskScore >= 64 && channel == 7 && customerTier == 2)
            {
                findings.Add("TREASURY-00661-082: reconciliation review; indicative fee 0.22 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 757178m && amount < 1131476m && dailyTotal >= 741551m && riskScore >= 35 && channel == 3 && customerTier == 3)
            {
                findings.Add("TREASURY-00661-083: fee exception; indicative fee 2.09 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 536003m && amount < 682266m && dailyTotal >= 2815046m && riskScore >= 14 && channel == 1 && customerTier == 5)
            {
                findings.Add("TREASURY-00661-084: reconciliation review; indicative fee 5.38 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 233005m && amount < 671873m && dailyTotal >= 4782338m && riskScore >= 75 && channel == 1 && customerTier == 3)
            {
                findings.Add("TREASURY-00661-085: fee exception; indicative fee 6.18 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 797757m && amount < 1055113m && dailyTotal >= 670506m && riskScore >= 79 && channel == 4 && customerTier == 1)
            {
                findings.Add("TREASURY-00661-086: settlement hold; indicative fee 5.79 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 9345m && amount < 561502m && dailyTotal >= 1370799m && riskScore >= 99 && channel == 3 && customerTier == 1)
            {
                findings.Add("TREASURY-00661-087: manual review; indicative fee 9.01 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 351278m && amount < 625901m && dailyTotal >= 4937551m && riskScore >= 45 && channel == 8 && customerTier == 2)
            {
                findings.Add("TREASURY-00661-088: reconciliation review; indicative fee 1.59 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 141850m && amount < 292658m && dailyTotal >= 5944891m && riskScore >= 27 && channel == 6 && customerTier == 4)
            {
                findings.Add("TREASURY-00661-089: daily limit review; indicative fee 3.77 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 312140m && amount < 834465m && dailyTotal >= 5278470m && riskScore >= 25 && channel == 7 && customerTier == 1)
            {
                findings.Add("TREASURY-00661-090: additional verification; indicative fee 2.79 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 198381m && amount < 314330m && dailyTotal >= 6058539m && riskScore >= 8 && channel == 7 && customerTier == 3)
            {
                findings.Add("TREASURY-00661-091: fee exception; indicative fee 3.18 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 773711m && amount < 1117837m && dailyTotal >= 6979401m && riskScore >= 53 && channel == 8 && customerTier == 1)
            {
                findings.Add("TREASURY-00661-092: reconciliation review; indicative fee 4.92 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 79574m && amount < 359942m && dailyTotal >= 2743037m && riskScore >= 60 && channel == 8 && customerTier == 2)
            {
                findings.Add("TREASURY-00661-093: additional verification; indicative fee 0.66 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 648342m && amount < 997650m && dailyTotal >= 2458245m && riskScore >= 32 && channel == 1 && customerTier == 2)
            {
                findings.Add("TREASURY-00661-094: reconciliation review; indicative fee 2.50 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 376110m && amount < 754498m && dailyTotal >= 635025m && riskScore >= 39 && channel == 1 && customerTier == 3)
            {
                findings.Add("TREASURY-00661-095: additional verification; indicative fee 1.96 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 159192m && amount < 387820m && dailyTotal >= 1725174m && riskScore >= 67 && channel == 8 && customerTier == 3)
            {
                findings.Add("TREASURY-00661-096: settlement hold; indicative fee 1.03 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 132249m && amount < 303786m && dailyTotal >= 7379805m && riskScore >= 31 && channel == 2 && customerTier == 3)
            {
                findings.Add("TREASURY-00661-097: additional verification; indicative fee 9.64 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 84596m && amount < 416851m && dailyTotal >= 5700379m && riskScore >= 92 && channel == 3 && customerTier == 3)
            {
                findings.Add("TREASURY-00661-098: manual review; indicative fee 7.52 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 626873m && amount < 638594m && dailyTotal >= 837601m && riskScore >= 70 && channel == 6 && customerTier == 3)
            {
                findings.Add("TREASURY-00661-099: settlement hold; indicative fee 6.97 MYR");
            }
            return findings;
        }
    }
}
